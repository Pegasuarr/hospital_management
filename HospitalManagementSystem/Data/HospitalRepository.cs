using System;
using System.Collections.Generic;
using System.Data;
using HospitalManagementSystem.Models;
using Npgsql;

namespace HospitalManagementSystem.Data
{
    public static class HospitalRepository
    {
        public static User? CurrentUser { get; set; }

        public static User? Login(string username, string password)
        {
            const string sql = @"
                SELECT UserID, Username, FullName, Role
                FROM Users
                WHERE LOWER(Username) = LOWER(@u) AND PasswordHash = @p
                LIMIT 1;";

            DataTable dt = DatabaseHelper.Query(sql,
                new NpgsqlParameter("@u", username.Trim()),
                new NpgsqlParameter("@p", password.Trim()));

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new User
            {
                UserID = Convert.ToInt32(r["userid"]),
                Username = r["username"].ToString() ?? "",
                FullName = r["fullname"].ToString() ?? "",
                Role = r["role"].ToString() ?? "Admin"
            };
        }

        public static (int Patients, int Doctors, int Appointments) GetDashboardCounts()
        {
            int p = Convert.ToInt32(DatabaseHelper.Scalar("SELECT COUNT(*) FROM Patients") ?? 0);
            int d = Convert.ToInt32(DatabaseHelper.Scalar("SELECT COUNT(*) FROM Doctors") ?? 0);
            int a = Convert.ToInt32(DatabaseHelper.Scalar("SELECT COUNT(*) FROM Appointments") ?? 0);
            return (p, d, a);
        }

        // --- Patients ---

        public static DataTable GetPatients(string search = "")
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return DatabaseHelper.Query(
                    "SELECT PatientID, FullName, Age, Gender, Phone, Diagnosis, Status FROM Patients ORDER BY PatientID DESC;");
            }

            return DatabaseHelper.Query(
                @"SELECT PatientID, FullName, Age, Gender, Phone, Diagnosis, Status
                  FROM Patients
                  WHERE FullName ILIKE @q OR Diagnosis ILIKE @q OR Phone ILIKE @q
                  ORDER BY PatientID DESC;",
                new NpgsqlParameter("@q", $"%{search.Trim()}%"));
        }

        public static List<Patient> GetPatientList()
        {
            var list = new List<Patient>();
            DataTable dt = DatabaseHelper.Query("SELECT PatientID, FullName FROM Patients ORDER BY FullName ASC;");
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new Patient
                {
                    PatientID = Convert.ToInt32(r["patientid"]),
                    FullName = r["fullname"].ToString() ?? ""
                });
            }
            return list;
        }

        public static void SavePatient(Patient p)
        {
            if (p.PatientID == 0)
            {
                DatabaseHelper.Execute(
                    @"INSERT INTO Patients (FullName, Age, Gender, Phone, Diagnosis, Status)
                      VALUES (@name, @age, @gender, @phone, @diag, @status);",
                    new NpgsqlParameter("@name", p.FullName),
                    new NpgsqlParameter("@age", p.Age),
                    new NpgsqlParameter("@gender", p.Gender),
                    new NpgsqlParameter("@phone", p.Phone),
                    new NpgsqlParameter("@diag", p.Diagnosis),
                    new NpgsqlParameter("@status", p.Status));
            }
            else
            {
                DatabaseHelper.Execute(
                    @"UPDATE Patients
                      SET FullName = @name, Age = @age, Gender = @gender, Phone = @phone, Diagnosis = @diag, Status = @status
                      WHERE PatientID = @id;",
                    new NpgsqlParameter("@id", p.PatientID),
                    new NpgsqlParameter("@name", p.FullName),
                    new NpgsqlParameter("@age", p.Age),
                    new NpgsqlParameter("@gender", p.Gender),
                    new NpgsqlParameter("@phone", p.Phone),
                    new NpgsqlParameter("@diag", p.Diagnosis),
                    new NpgsqlParameter("@status", p.Status));
            }
        }

        public static void DeletePatient(int patientId)
        {
            DatabaseHelper.Execute("DELETE FROM Patients WHERE PatientID = @id;", new NpgsqlParameter("@id", patientId));
        }

        // --- Doctors ---

        public static DataTable GetDoctors(string search = "")
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return DatabaseHelper.Query(
                    "SELECT DoctorID, FullName, Specialization, Phone, RoomNumber, IsAvailable FROM Doctors ORDER BY DoctorID ASC;");
            }

            return DatabaseHelper.Query(
                @"SELECT DoctorID, FullName, Specialization, Phone, RoomNumber, IsAvailable
                  FROM Doctors
                  WHERE FullName ILIKE @q OR Specialization ILIKE @q
                  ORDER BY DoctorID ASC;",
                new NpgsqlParameter("@q", $"%{search.Trim()}%"));
        }

        public static List<Doctor> GetDoctorList()
        {
            var list = new List<Doctor>();
            DataTable dt = DatabaseHelper.Query("SELECT DoctorID, FullName, Specialization FROM Doctors ORDER BY FullName ASC;");
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new Doctor
                {
                    DoctorID = Convert.ToInt32(r["doctorid"]),
                    FullName = r["fullname"].ToString() ?? "",
                    Specialization = r["specialization"].ToString() ?? ""
                });
            }
            return list;
        }

        public static void SaveDoctor(Doctor d)
        {
            if (d.DoctorID == 0)
            {
                DatabaseHelper.Execute(
                    @"INSERT INTO Doctors (FullName, Specialization, Phone, RoomNumber, IsAvailable)
                      VALUES (@name, @spec, @phone, @room, @avail);",
                    new NpgsqlParameter("@name", d.FullName),
                    new NpgsqlParameter("@spec", d.Specialization),
                    new NpgsqlParameter("@phone", d.Phone),
                    new NpgsqlParameter("@room", d.RoomNumber),
                    new NpgsqlParameter("@avail", d.IsAvailable));
            }
            else
            {
                DatabaseHelper.Execute(
                    @"UPDATE Doctors
                      SET FullName = @name, Specialization = @spec, Phone = @phone, RoomNumber = @room, IsAvailable = @avail
                      WHERE DoctorID = @id;",
                    new NpgsqlParameter("@id", d.DoctorID),
                    new NpgsqlParameter("@name", d.FullName),
                    new NpgsqlParameter("@spec", d.Specialization),
                    new NpgsqlParameter("@phone", d.Phone),
                    new NpgsqlParameter("@room", d.RoomNumber),
                    new NpgsqlParameter("@avail", d.IsAvailable));
            }
        }

        public static void DeleteDoctor(int doctorId)
        {
            DatabaseHelper.Execute("DELETE FROM Doctors WHERE DoctorID = @id;", new NpgsqlParameter("@id", doctorId));
        }

        // --- Appointments ---

        public static DataTable GetAppointments(string search = "")
        {
            string baseSql = @"
                SELECT a.AppointmentID,
                       p.FullName AS Patient,
                       d.FullName AS Doctor,
                       a.AppointmentDate,
                       a.Reason,
                       a.Status,
                       a.PatientID,
                       a.DoctorID
                FROM Appointments a
                JOIN Patients p ON a.PatientID = p.PatientID
                JOIN Doctors d ON a.DoctorID = d.DoctorID";

            if (string.IsNullOrWhiteSpace(search))
            {
                return DatabaseHelper.Query(baseSql + " ORDER BY a.AppointmentDate DESC;");
            }

            return DatabaseHelper.Query(
                baseSql + " WHERE p.FullName ILIKE @q OR d.FullName ILIKE @q OR a.Reason ILIKE @q ORDER BY a.AppointmentDate DESC;",
                new NpgsqlParameter("@q", $"%{search.Trim()}%"));
        }

        public static void SaveAppointment(Appointment a)
        {
            if (a.AppointmentID == 0)
            {
                DatabaseHelper.Execute(
                    @"INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate, Reason, Status)
                      VALUES (@pid, @did, @dt, @reason, @status);",
                    new NpgsqlParameter("@pid", a.PatientID),
                    new NpgsqlParameter("@did", a.DoctorID),
                    new NpgsqlParameter("@dt", a.AppointmentDate),
                    new NpgsqlParameter("@reason", a.Reason),
                    new NpgsqlParameter("@status", a.Status));
            }
            else
            {
                DatabaseHelper.Execute(
                    @"UPDATE Appointments
                      SET PatientID = @pid, DoctorID = @did, AppointmentDate = @dt, Reason = @reason, Status = @status
                      WHERE AppointmentID = @id;",
                    new NpgsqlParameter("@id", a.AppointmentID),
                    new NpgsqlParameter("@pid", a.PatientID),
                    new NpgsqlParameter("@did", a.DoctorID),
                    new NpgsqlParameter("@dt", a.AppointmentDate),
                    new NpgsqlParameter("@reason", a.Reason),
                    new NpgsqlParameter("@status", a.Status));
            }
        }

        public static void DeleteAppointment(int appointmentId)
        {
            DatabaseHelper.Execute("DELETE FROM Appointments WHERE AppointmentID = @id;", new NpgsqlParameter("@id", appointmentId));
        }
    }
}
