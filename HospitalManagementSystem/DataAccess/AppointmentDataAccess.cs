using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.DataAccess
{
    public class AppointmentDataAccess
    {
        public DataTable GetAllAppointments()
        {
            string query = @"SELECT a.AppointmentID, 
                                    p.PatientID, p.FullName AS PatientName, p.PhoneNumber AS PatientPhone,
                                    d.DoctorID, d.FullName AS DoctorName, d.Specialization,
                                    a.AppointmentDateTime, a.Status, a.Reason
                             FROM Appointments a
                             INNER JOIN Patients p ON a.PatientID = p.PatientID
                             INNER JOIN Doctors d ON a.DoctorID = d.DoctorID
                             ORDER BY a.AppointmentDateTime DESC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetTodayAppointments()
        {
            string dateFilter = DatabaseHelper.IsPostgreSql
                ? "CAST(a.AppointmentDateTime AS DATE) = CURRENT_DATE"
                : "CAST(a.AppointmentDateTime AS DATE) = CAST(GETDATE() AS DATE)";

            string query = $@"SELECT a.AppointmentID, 
                                    p.PatientID, p.FullName AS PatientName,
                                    d.DoctorID, d.FullName AS DoctorName, d.RoomNumber,
                                    a.AppointmentDateTime, a.Status, a.Reason
                             FROM Appointments a
                             INNER JOIN Patients p ON a.PatientID = p.PatientID
                             INNER JOIN Doctors d ON a.DoctorID = d.DoctorID
                             WHERE {dateFilter}
                             ORDER BY a.AppointmentDateTime ASC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable SearchAppointments(string keyword, string status = "All", DateTime? filterDate = null)
        {
            string query = @"SELECT a.AppointmentID, 
                                    p.PatientID, p.FullName AS PatientName, p.PhoneNumber AS PatientPhone,
                                    d.DoctorID, d.FullName AS DoctorName, d.Specialization,
                                    a.AppointmentDateTime, a.Status, a.Reason
                             FROM Appointments a
                             INNER JOIN Patients p ON a.PatientID = p.PatientID
                             INNER JOIN Doctors d ON a.DoctorID = d.DoctorID
                             WHERE 1=1 ";

            List<SqlParameter> parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (p.FullName LIKE @Keyword OR d.FullName LIKE @Keyword OR a.Reason LIKE @Keyword)";
                parameters.Add(new SqlParameter("@Keyword", $"%{keyword.Trim()}%"));
            }

            if (!string.IsNullOrWhiteSpace(status) && status != "All")
            {
                query += " AND a.Status = @Status";
                parameters.Add(new SqlParameter("@Status", status));
            }

            if (filterDate.HasValue)
            {
                query += " AND CAST(a.AppointmentDateTime AS DATE) = CAST(@FilterDate AS DATE)";
                parameters.Add(new SqlParameter("@FilterDate", filterDate.Value.Date));
            }

            query += " ORDER BY a.AppointmentDateTime DESC";

            return DatabaseHelper.ExecuteQuery(query, parameters.ToArray());
        }

        /// <summary>
        /// Checks if a doctor already has an active scheduled appointment within 30 minutes of target time.
        /// </summary>
        public bool HasConflict(int doctorId, DateTime targetDateTime, int? excludeAppointmentId, out string conflictDetails)
        {
            conflictDetails = string.Empty;

            DateTime windowStart = targetDateTime.AddMinutes(-30);
            DateTime windowEnd = targetDateTime.AddMinutes(30);

            string query = @"SELECT a.AppointmentID, a.AppointmentDateTime, p.FullName AS PatientName
                             FROM Appointments a
                             INNER JOIN Patients p ON a.PatientID = p.PatientID
                             WHERE a.DoctorID = @DoctorID 
                                AND a.Status = 'Scheduled'
                                AND a.AppointmentDateTime >= @Start 
                                AND a.AppointmentDateTime <= @End";

            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@DoctorID", doctorId),
                new SqlParameter("@Start", windowStart),
                new SqlParameter("@End", windowEnd)
            };

            if (excludeAppointmentId.HasValue && excludeAppointmentId.Value > 0)
            {
                query += " AND a.AppointmentID <> @ExcludeID";
                parameters.Add(new SqlParameter("@ExcludeID", excludeAppointmentId.Value));
            }

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters.ToArray());
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                DateTime time = Convert.ToDateTime(row["AppointmentDateTime"]);
                string pat = row["PatientName"].ToString() ?? "Unknown";
                conflictDetails = $"Doctor already has an appointment with {pat} at {time:hh:mm tt} (ID: #{row["AppointmentID"]}).";
                return true;
            }

            return false;
        }

        public int BookAppointment(Appointment appt)
        {
            string query = DatabaseHelper.IsPostgreSql
                ? @"INSERT INTO Appointments (PatientID, DoctorID, AppointmentDateTime, Status, Reason)
                   VALUES (@PatientID, @DoctorID, @AppointmentDateTime, @Status, @Reason)
                   RETURNING AppointmentID;"
                : @"INSERT INTO Appointments (PatientID, DoctorID, AppointmentDateTime, Status, Reason)
                   VALUES (@PatientID, @DoctorID, @AppointmentDateTime, @Status, @Reason);
                   SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@PatientID", appt.PatientID),
                new SqlParameter("@DoctorID", appt.DoctorID),
                new SqlParameter("@AppointmentDateTime", appt.AppointmentDateTime),
                new SqlParameter("@Status", appt.Status),
                new SqlParameter("@Reason", (object?)appt.Reason?.Trim() ?? DBNull.Value)
            };

            object? result = DatabaseHelper.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }

        public bool UpdateAppointment(Appointment appt)
        {
            string query = @"UPDATE Appointments 
                             SET PatientID = @PatientID, 
                                 DoctorID = @DoctorID, 
                                 AppointmentDateTime = @AppointmentDateTime, 
                                 Status = @Status, 
                                 Reason = @Reason 
                             WHERE AppointmentID = @AppointmentID";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@AppointmentID", appt.AppointmentID),
                new SqlParameter("@PatientID", appt.PatientID),
                new SqlParameter("@DoctorID", appt.DoctorID),
                new SqlParameter("@AppointmentDateTime", appt.AppointmentDateTime),
                new SqlParameter("@Status", appt.Status),
                new SqlParameter("@Reason", (object?)appt.Reason?.Trim() ?? DBNull.Value)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateStatus(int appointmentId, string newStatus)
        {
            string query = "UPDATE Appointments SET Status = @Status WHERE AppointmentID = @AppointmentID";
            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@AppointmentID", appointmentId),
                new SqlParameter("@Status", newStatus)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteAppointment(int appointmentId)
        {
            string query = "DELETE FROM Appointments WHERE AppointmentID = @AppointmentID";
            SqlParameter[] parameters = new[] { new SqlParameter("@AppointmentID", appointmentId) };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
