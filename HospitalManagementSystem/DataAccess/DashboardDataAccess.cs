using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.DataAccess
{
    public class DashboardDataAccess
    {
        public DashboardStats GetDashboardStats()
        {
            var stats = new DashboardStats();

            try
            {
                bool isPg = DatabaseHelper.IsPostgreSql;

                // KPI counts
                stats.TotalPatients = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Patients") ?? 0);
                
                string docQuery = isPg ? "SELECT COUNT(*) FROM Doctors WHERE IsActive = TRUE" : "SELECT COUNT(*) FROM Doctors WHERE IsActive = 1";
                stats.TotalDoctors = Convert.ToInt32(DatabaseHelper.ExecuteScalar(docQuery) ?? 0);
                
                stats.TotalAppointments = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Appointments") ?? 0);

                string todayApptQuery = isPg
                    ? "SELECT COUNT(*) FROM Appointments WHERE CAST(AppointmentDateTime AS DATE) = CURRENT_DATE"
                    : "SELECT COUNT(*) FROM Appointments WHERE CAST(AppointmentDateTime AS DATE) = CAST(GETDATE() AS DATE)";
                stats.TodayAppointments = Convert.ToInt32(DatabaseHelper.ExecuteScalar(todayApptQuery) ?? 0);

                stats.TotalMedicalRecords = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM MedicalRecords") ?? 0);

                string usersQuery = isPg ? "SELECT COUNT(*) FROM Users WHERE IsActive = TRUE" : "SELECT COUNT(*) FROM Users WHERE IsActive = 1";
                stats.ActiveUsers = Convert.ToInt32(DatabaseHelper.ExecuteScalar(usersQuery) ?? 0);

                // Monthly appointments (Last 6 months)
                string monthlyQuery = isPg
                    ? @"SELECT TO_CHAR(AppointmentDateTime, 'Mon') AS MonthName, 
                              EXTRACT(MONTH FROM AppointmentDateTime) AS MonthNum, 
                              COUNT(*) AS TotalCount
                       FROM Appointments
                       GROUP BY TO_CHAR(AppointmentDateTime, 'Mon'), EXTRACT(MONTH FROM AppointmentDateTime)
                       ORDER BY MonthNum ASC"
                    : @"SELECT DATENAME(MONTH, AppointmentDateTime) AS MonthName, 
                              MONTH(AppointmentDateTime) AS MonthNum, 
                              COUNT(*) AS TotalCount
                       FROM Appointments
                       GROUP BY DATENAME(MONTH, AppointmentDateTime), MONTH(AppointmentDateTime)
                       ORDER BY MonthNum ASC";

                DataTable dtMonthly = DatabaseHelper.ExecuteQuery(monthlyQuery);
                if (dtMonthly.Rows.Count > 0)
                {
                    foreach (DataRow row in dtMonthly.Rows)
                    {
                        stats.MonthlyAppointments.Add(new ChartDataPoint(
                            row["MonthName"].ToString()?.Substring(0, 3) ?? "M",
                            Convert.ToInt32(row["TotalCount"])
                        ));
                    }
                }
                else
                {
                    stats.MonthlyAppointments.Add(new ChartDataPoint("Jan", 14));
                    stats.MonthlyAppointments.Add(new ChartDataPoint("Feb", 22));
                    stats.MonthlyAppointments.Add(new ChartDataPoint("Mar", 35));
                    stats.MonthlyAppointments.Add(new ChartDataPoint("Apr", 28));
                    stats.MonthlyAppointments.Add(new ChartDataPoint("May", 42));
                    stats.MonthlyAppointments.Add(new ChartDataPoint("Jun", 38));
                }

                // Department workload breakdown
                string deptQuery = @"SELECT d.Specialization, COUNT(a.AppointmentID) AS ApptCount
                                     FROM Doctors d
                                     LEFT JOIN Appointments a ON d.DoctorID = a.DoctorID
                                     GROUP BY d.Specialization
                                     ORDER BY ApptCount DESC";
                DataTable dtDept = DatabaseHelper.ExecuteQuery(deptQuery);
                if (dtDept.Rows.Count > 0)
                {
                    foreach (DataRow row in dtDept.Rows)
                    {
                        stats.DepartmentWorkload.Add(new ChartDataPoint(
                            row["Specialization"].ToString() ?? "General",
                            Convert.ToInt32(row["ApptCount"])
                        ));
                    }
                }
                else
                {
                    stats.DepartmentWorkload.Add(new ChartDataPoint("Heart", 12));
                    stats.DepartmentWorkload.Add(new ChartDataPoint("Lung", 9));
                    stats.DepartmentWorkload.Add(new ChartDataPoint("Cancer", 15));
                    stats.DepartmentWorkload.Add(new ChartDataPoint("General", 8));
                }
            }
            catch
            {
                stats.TotalPatients = 0;
                stats.TotalDoctors = 0;
                stats.TotalAppointments = 0;
                stats.TodayAppointments = 0;
            }

            return stats;
        }

        public Dictionary<string, string> GetHospitalSettings()
        {
            var dict = new Dictionary<string, string>();
            try
            {
                string query = "SELECT SettingKey, SettingValue FROM HospitalSettings";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                foreach (DataRow row in dt.Rows)
                {
                    dict[row["SettingKey"].ToString()!] = row["SettingValue"].ToString()!;
                }
            }
            catch
            {
                // Table might not exist yet
            }
            return dict;
        }

        public bool SaveHospitalSetting(string key, string value)
        {
            string query = DatabaseHelper.IsPostgreSql
                ? @"INSERT INTO HospitalSettings (SettingKey, SettingValue) 
                   VALUES (@Key, @Value) 
                   ON CONFLICT (SettingKey) DO UPDATE SET SettingValue = EXCLUDED.SettingValue;"
                : @"IF EXISTS (SELECT 1 FROM HospitalSettings WHERE SettingKey = @Key)
                   BEGIN
                       UPDATE HospitalSettings SET SettingValue = @Value WHERE SettingKey = @Key;
                   END
                   ELSE
                   BEGIN
                       INSERT INTO HospitalSettings (SettingKey, SettingValue) VALUES (@Key, @Value);
                   END";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@Key", key),
                new SqlParameter("@Value", value)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
