using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.DataAccess
{
    public class MedicalRecordDataAccess
    {
        public DataTable GetAllRecords()
        {
            string query = @"SELECT m.RecordID, 
                                    p.PatientID, p.FullName AS PatientName, p.Gender AS PatientGender, p.BloodGroup AS PatientBloodGroup,
                                    d.DoctorID, d.FullName AS DoctorName, d.Specialization,
                                    m.RecordDate, m.Symptoms, m.Diagnosis, m.Treatment, m.Prescription
                             FROM MedicalRecords m
                             INNER JOIN Patients p ON m.PatientID = p.PatientID
                             INNER JOIN Doctors d ON m.DoctorID = d.DoctorID
                             ORDER BY m.RecordDate DESC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetRecordsByPatient(int patientId)
        {
            string query = @"SELECT m.RecordID, 
                                    p.PatientID, p.FullName AS PatientName,
                                    d.DoctorID, d.FullName AS DoctorName, d.Specialization,
                                    m.RecordDate, m.Symptoms, m.Diagnosis, m.Treatment, m.Prescription
                             FROM MedicalRecords m
                             INNER JOIN Patients p ON m.PatientID = p.PatientID
                             INNER JOIN Doctors d ON m.DoctorID = d.DoctorID
                             WHERE m.PatientID = @PatientID
                             ORDER BY m.RecordDate DESC";

            SqlParameter[] parameters = new[] { new SqlParameter("@PatientID", patientId) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable SearchRecords(string keyword)
        {
            string query = @"SELECT m.RecordID, 
                                    p.PatientID, p.FullName AS PatientName, p.Gender AS PatientGender, p.BloodGroup AS PatientBloodGroup,
                                    d.DoctorID, d.FullName AS DoctorName, d.Specialization,
                                    m.RecordDate, m.Symptoms, m.Diagnosis, m.Treatment, m.Prescription
                             FROM MedicalRecords m
                             INNER JOIN Patients p ON m.PatientID = p.PatientID
                             INNER JOIN Doctors d ON m.DoctorID = d.DoctorID
                             WHERE 1=1 ";

            List<SqlParameter> parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (p.FullName LIKE @Keyword OR d.FullName LIKE @Keyword OR m.Diagnosis LIKE @Keyword OR m.Symptoms LIKE @Keyword OR m.Prescription LIKE @Keyword)";
                parameters.Add(new SqlParameter("@Keyword", $"%{keyword.Trim()}%"));
            }

            query += " ORDER BY m.RecordDate DESC";

            return DatabaseHelper.ExecuteQuery(query, parameters.ToArray());
        }

        public MedicalRecord? GetRecordById(int recordId)
        {
            string query = @"SELECT m.RecordID, 
                                    p.PatientID, p.FullName AS PatientName, p.Gender AS PatientGender, p.BloodGroup AS PatientBloodGroup,
                                    d.DoctorID, d.FullName AS DoctorName, d.Specialization,
                                    m.RecordDate, m.Symptoms, m.Diagnosis, m.Treatment, m.Prescription
                             FROM MedicalRecords m
                             INNER JOIN Patients p ON m.PatientID = p.PatientID
                             INNER JOIN Doctors d ON m.DoctorID = d.DoctorID
                             WHERE m.RecordID = @RecordID";

            SqlParameter[] parameters = new[] { new SqlParameter("@RecordID", recordId) };
            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new MedicalRecord
                {
                    RecordID = Convert.ToInt32(row["RecordID"]),
                    PatientID = Convert.ToInt32(row["PatientID"]),
                    DoctorID = Convert.ToInt32(row["DoctorID"]),
                    PatientName = row["PatientName"].ToString() ?? "",
                    PatientGender = row["PatientGender"]?.ToString() ?? "",
                    PatientBloodGroup = row["PatientBloodGroup"]?.ToString() ?? "",
                    DoctorName = row["DoctorName"].ToString() ?? "",
                    DoctorSpecialization = row["Specialization"]?.ToString() ?? "",
                    RecordDate = Convert.ToDateTime(row["RecordDate"]),
                    Symptoms = row["Symptoms"]?.ToString(),
                    Diagnosis = row["Diagnosis"].ToString() ?? "",
                    Treatment = row["Treatment"]?.ToString(),
                    Prescription = row["Prescription"]?.ToString()
                };
            }
            return null;
        }

        public int AddRecord(MedicalRecord record)
        {
            string query = DatabaseHelper.IsPostgreSql
                ? @"INSERT INTO MedicalRecords (PatientID, DoctorID, RecordDate, Symptoms, Diagnosis, Treatment, Prescription)
                   VALUES (@PatientID, @DoctorID, @RecordDate, @Symptoms, @Diagnosis, @Treatment, @Prescription)
                   RETURNING RecordID;"
                : @"INSERT INTO MedicalRecords (PatientID, DoctorID, RecordDate, Symptoms, Diagnosis, Treatment, Prescription)
                   VALUES (@PatientID, @DoctorID, @RecordDate, @Symptoms, @Diagnosis, @Treatment, @Prescription);
                   SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@PatientID", record.PatientID),
                new SqlParameter("@DoctorID", record.DoctorID),
                new SqlParameter("@RecordDate", record.RecordDate),
                new SqlParameter("@Symptoms", (object?)record.Symptoms?.Trim() ?? DBNull.Value),
                new SqlParameter("@Diagnosis", record.Diagnosis.Trim()),
                new SqlParameter("@Treatment", (object?)record.Treatment?.Trim() ?? DBNull.Value),
                new SqlParameter("@Prescription", (object?)record.Prescription?.Trim() ?? DBNull.Value)
            };

            object? result = DatabaseHelper.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }

        public bool UpdateRecord(MedicalRecord record)
        {
            string query = @"UPDATE MedicalRecords 
                             SET PatientID = @PatientID, 
                                 DoctorID = @DoctorID, 
                                 RecordDate = @RecordDate, 
                                 Symptoms = @Symptoms, 
                                 Diagnosis = @Diagnosis, 
                                 Treatment = @Treatment, 
                                 Prescription = @Prescription 
                             WHERE RecordID = @RecordID";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@RecordID", record.RecordID),
                new SqlParameter("@PatientID", record.PatientID),
                new SqlParameter("@DoctorID", record.DoctorID),
                new SqlParameter("@RecordDate", record.RecordDate),
                new SqlParameter("@Symptoms", (object?)record.Symptoms?.Trim() ?? DBNull.Value),
                new SqlParameter("@Diagnosis", record.Diagnosis.Trim()),
                new SqlParameter("@Treatment", (object?)record.Treatment?.Trim() ?? DBNull.Value),
                new SqlParameter("@Prescription", (object?)record.Prescription?.Trim() ?? DBNull.Value)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteRecord(int recordId)
        {
            string query = "DELETE FROM MedicalRecords WHERE RecordID = @RecordID";
            SqlParameter[] parameters = new[] { new SqlParameter("@RecordID", recordId) };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
