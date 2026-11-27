using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.DataAccess
{
    public class PatientDataAccess
    {
        public static void EnsureRoomsSeeded()
        {
            try
            {
                if (DatabaseHelper.IsPostgreSql)
                {
                    string sql = @"
                        INSERT INTO Rooms (RoomNumber, RoomType, TotalBeds, FloorNumber, IsAvailable)
                        SELECT r, 'General Ward', 1, 1, TRUE
                        FROM generate_series(101, 110) AS r
                        ON CONFLICT (RoomNumber) DO NOTHING;";
                    DatabaseHelper.ExecuteNonQuery(sql);
                    return;
                }

                string sqlServer = @"
                    IF OBJECT_ID('dbo.Rooms', 'U') IS NOT NULL
                    BEGIN
                        IF (SELECT COUNT(1) FROM dbo.Rooms) < 10
                        BEGIN
                            INSERT INTO dbo.Rooms (RoomNumber, IsAvailable)
                            SELECT v.RoomNum, 1
                            FROM (VALUES (101), (102), (103), (104), (105), (106), (107), (108), (109), (110)) AS v(RoomNum)
                            WHERE NOT EXISTS (SELECT 1 FROM dbo.Rooms r WHERE r.RoomNumber = v.RoomNum);
                        END
                    END";
                DatabaseHelper.ExecuteNonQuery(sqlServer);
            }
            catch { }
        }

        // ==========================================
        // 1. REGISTER PATIENT (Logic Case 1)
        // User inputs: ID, Name, Age (>=0), Disease
        // ==========================================
        public bool RegisterPatient(int? customId, string name, int age, string disease, out int finalId, out string error)
        {
            finalId = 0;
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(name))
            {
                error = "****Name cannot be empty. Please enter patient's name again.****";
                return false;
            }

            if (age < 0)
            {
                error = "****Age cannot be negative. Please enter a valid age.****";
                return false;
            }

            if (string.IsNullOrWhiteSpace(disease))
            {
                error = "****Disease cannot be empty. Please enter patient's disease again.****";
                return false;
            }

            try
            {
                if (DatabaseHelper.IsPostgreSql)
                {
                    if (customId.HasValue && customId.Value > 0)
                    {
                        string checkIdQuery = "SELECT COUNT(1) FROM Patients WHERE PatientID = @PatientID";
                        int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkIdQuery, new[] { new SqlParameter("@PatientID", customId.Value) }));
                        if (count > 0)
                        {
                            error = $"Patient with ID #{customId.Value} already exists in the system. Please use a unique ID or leave blank to auto-generate.";
                            return false;
                        }

                        string insertCustom = @"INSERT INTO Patients (PatientID, FullName, Age, Disease, IsDischarged, RoomNumber, BillAmount, RegisteredDate)
                                                VALUES (@PatientID, @Name, @Age, @Disease, FALSE, NULL, 0.0, CURRENT_TIMESTAMP)";
                        SqlParameter[] parameters = new[]
                        {
                            new SqlParameter("@PatientID", customId.Value),
                            new SqlParameter("@Name", name.Trim()),
                            new SqlParameter("@Age", age),
                            new SqlParameter("@Disease", disease.Trim())
                        };
                        DatabaseHelper.ExecuteNonQuery(insertCustom, parameters);
                        finalId = customId.Value;
                        return true;
                    }
                    else
                    {
                        string autoInsert = @"INSERT INTO Patients (FullName, Age, Disease, IsDischarged, RoomNumber, BillAmount, RegisteredDate)
                                              VALUES (@Name, @Age, @Disease, FALSE, NULL, 0.0, CURRENT_TIMESTAMP)
                                              RETURNING PatientID;";
                        SqlParameter[] parameters = new[]
                        {
                            new SqlParameter("@Name", name.Trim()),
                            new SqlParameter("@Age", age),
                            new SqlParameter("@Disease", disease.Trim())
                        };
                        object? res = DatabaseHelper.ExecuteScalar(autoInsert, parameters);
                        finalId = Convert.ToInt32(res);
                        return true;
                    }
                }

                // Check if user entered a custom Patient ID (SQL Server path)
                if (customId.HasValue && customId.Value > 0)
                {
                    string checkIdQuery = "SELECT COUNT(1) FROM Patients WHERE PatientID = @PatientID";
                    int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkIdQuery, new[] { new SqlParameter("@PatientID", customId.Value) }));
                    if (count > 0)
                    {
                        error = $"Patient with ID #{customId.Value} already exists in the system. Please use a unique ID or leave blank to auto-generate.";
                        return false;
                    }

                    string insertCustomQuery = @"
                        IF OBJECTPROPERTY(OBJECT_ID('dbo.Patients'), 'TableHasIdentity') = 1
                        BEGIN
                            SET IDENTITY_INSERT dbo.Patients ON;
                            INSERT INTO dbo.Patients (PatientID, FullName, Age, Disease, IsDischarged, RoomNumber, BillAmount, RegisteredDate)
                            VALUES (@PatientID, @Name, @Age, @Disease, 0, NULL, 0.0, GETDATE());
                            SET IDENTITY_INSERT dbo.Patients OFF;
                        END
                        ELSE
                        BEGIN
                            INSERT INTO dbo.Patients (PatientID, FullName, Age, Disease, IsDischarged, RoomNumber, BillAmount, RegisteredDate)
                            VALUES (@PatientID, @Name, @Age, @Disease, 0, NULL, 0.0, GETDATE());
                        END";

                    SqlParameter[] parameters = new[]
                    {
                        new SqlParameter("@PatientID", customId.Value),
                        new SqlParameter("@Name", name.Trim()),
                        new SqlParameter("@Age", age),
                        new SqlParameter("@Disease", disease.Trim())
                    };

                    DatabaseHelper.ExecuteNonQuery(insertCustomQuery, parameters);
                    finalId = customId.Value;
                    return true;
                }
                else
                {
                    // Auto-increment ID (SQL Server path)
                    string autoInsertQuery = @"
                        IF OBJECTPROPERTY(OBJECT_ID('dbo.Patients'), 'TableHasIdentity') = 1
                        BEGIN
                            INSERT INTO dbo.Patients (FullName, Age, Disease, IsDischarged, RoomNumber, BillAmount, RegisteredDate)
                            VALUES (@Name, @Age, @Disease, 0, NULL, 0.0, GETDATE());
                            SELECT SCOPE_IDENTITY();
                        END
                        ELSE
                        BEGIN
                            DECLARE @NextID INT = ISNULL((SELECT MAX(PatientID) FROM dbo.Patients), 0) + 1;
                            INSERT INTO dbo.Patients (PatientID, FullName, Age, Disease, IsDischarged, RoomNumber, BillAmount, RegisteredDate)
                            VALUES (@NextID, @Name, @Age, @Disease, 0, NULL, 0.0, GETDATE());
                            SELECT @NextID;
                        END";

                    SqlParameter[] parameters = new[]
                    {
                        new SqlParameter("@Name", name.Trim()),
                        new SqlParameter("@Age", age),
                        new SqlParameter("@Disease", disease.Trim())
                    };

                    object? res = DatabaseHelper.ExecuteScalar(autoInsertQuery, parameters);
                    finalId = Convert.ToInt32(res);
                    return true;
                }
            }
            catch (Exception ex)
            {
                error = "Database error: " + ex.Message;
                return false;
            }
        }

        public bool RegisterPatient(string name, int age, string disease, out int newId, out string error)
        {
            return RegisterPatient(null, name, age, disease, out newId, out error);
        }

        // ==========================================
        // 2. ASSIGN DOCTOR (Logic Case 2)
        // Specializations: Heart, Lung, Cancer, General
        // ==========================================
        public bool AssignDoctor(int patientId, string specialization, out string doctorName, out string? photoPath, out string message)
        {
            doctorName = string.Empty;
            photoPath = null;
            message = string.Empty;

            specialization = specialization.Trim().ToLowerInvariant();

            if (specialization != "heart" && specialization != "lung" && specialization != "cancer" && specialization != "general")
            {
                message = "Invalid specialization. Please try again.";
                return false;
            }

            try
            {
                // Verify patient exists and is not discharged
                string checkPat = "SELECT PatientID, FullName, IsDischarged, AssignedDoctorID FROM Patients WHERE PatientID = @PatientID";
                DataTable dtPat = DatabaseHelper.ExecuteQuery(checkPat, new[] { new SqlParameter("@PatientID", patientId) });

                if (dtPat.Rows.Count == 0 || Convert.ToBoolean(dtPat.Rows[0]["IsDischarged"]))
                {
                    message = "Patient doesn't exist in the system or has been discharged.";
                    return false;
                }

                string patientName = dtPat.Rows[0]["FullName"].ToString() ?? "Patient";
                var prevDoctorId = dtPat.Rows[0]["AssignedDoctorID"];

                // Find available doctor with this specialization
                string findDoc = DatabaseHelper.IsPostgreSql
                    ? @"SELECT DoctorID, FullName, Specialization, PhotoPath 
                       FROM Doctors 
                       WHERE LOWER(Specialization) = @Spec AND IsAvailable = TRUE AND IsActive = TRUE
                       ORDER BY DoctorID ASC
                       LIMIT 1"
                    : @"SELECT TOP 1 DoctorID, FullName, Specialization, PhotoPath 
                       FROM Doctors 
                       WHERE LOWER(Specialization) = @Spec AND IsAvailable = 1 AND IsActive = 1
                       ORDER BY DoctorID ASC";

                DataTable dtDoc = DatabaseHelper.ExecuteQuery(findDoc, new[] { new SqlParameter("@Spec", specialization) });

                if (dtDoc.Rows.Count == 0)
                {
                    message = $"No {specialization} specialist is currently available.";
                    return false;
                }

                int newDoctorId = Convert.ToInt32(dtDoc.Rows[0]["DoctorID"]);
                doctorName = dtDoc.Rows[0]["FullName"].ToString() ?? "Doctor";
                photoPath = dtDoc.Rows[0]["PhotoPath"]?.ToString();

                // If patient already had a doctor assigned, release the old one
                if (prevDoctorId != DBNull.Value && Convert.ToInt32(prevDoctorId) != newDoctorId)
                {
                    string releaseOld = DatabaseHelper.IsPostgreSql
                        ? "UPDATE Doctors SET IsAvailable = TRUE WHERE DoctorID = @OldDocID"
                        : "UPDATE Doctors SET IsAvailable = 1 WHERE DoctorID = @OldDocID";
                    DatabaseHelper.ExecuteNonQuery(releaseOld, new[] { new SqlParameter("@OldDocID", Convert.ToInt32(prevDoctorId)) });
                }

                // 1. Mark doctor as unavailable
                string updateDoc = DatabaseHelper.IsPostgreSql
                    ? "UPDATE Doctors SET IsAvailable = FALSE WHERE DoctorID = @DoctorID"
                    : "UPDATE Doctors SET IsAvailable = 0 WHERE DoctorID = @DoctorID";
                DatabaseHelper.ExecuteNonQuery(updateDoc, new[] { new SqlParameter("@DoctorID", newDoctorId) });

                // 2. Assign doctor to patient
                string updatePat = "UPDATE Patients SET AssignedDoctorID = @DoctorID WHERE PatientID = @PatientID";
                DatabaseHelper.ExecuteNonQuery(updatePat, new[] {
                    new SqlParameter("@DoctorID", newDoctorId),
                    new SqlParameter("@PatientID", patientId)
                });

                string capSpec = char.ToUpper(specialization[0]) + specialization.Substring(1);
                message = $"{capSpec} specialist assigned to patient {patientName}";
                return true;
            }
            catch (Exception ex)
            {
                message = "Database error: " + ex.Message;
                return false;
            }
        }

        public bool AssignDoctor(int patientId, string specialization, out string message)
        {
            return AssignDoctor(patientId, specialization, out _, out _, out message);
        }

        // ==========================================
        // 3. CHECK-IN PATIENT TO ROOM (Logic Case 3: Rooms 101 - 110)
        // ==========================================
        public bool CheckInRoom(int patientId, int roomNumber, out string message)
        {
            message = string.Empty;

            if (roomNumber < 101 || roomNumber > 110)
            {
                message = "Invalid room number! Please enter a room number between 101-110.";
                return false;
            }

            try
            {
                EnsureRoomsSeeded();

                // Verify patient exists and is not discharged
                string checkPat = "SELECT PatientID, FullName, IsDischarged, RoomNumber FROM Patients WHERE PatientID = @PatientID";
                DataTable dtPat = DatabaseHelper.ExecuteQuery(checkPat, new[] { new SqlParameter("@PatientID", patientId) });

                if (dtPat.Rows.Count == 0 || Convert.ToBoolean(dtPat.Rows[0]["IsDischarged"]))
                {
                    message = "Patient doesn't exist in the system or has been discharged.";
                    return false;
                }

                // Check if patient already has a room
                if (dtPat.Rows[0]["RoomNumber"] != DBNull.Value)
                {
                    int currentRoom = Convert.ToInt32(dtPat.Rows[0]["RoomNumber"]);
                    message = $"Patient is already checked into room {currentRoom}";
                    return false;
                }

                // Check if room is available
                string checkRoom = "SELECT RoomNumber, IsAvailable FROM Rooms WHERE RoomNumber = @RoomNumber";
                DataTable dtRoom = DatabaseHelper.ExecuteQuery(checkRoom, new[] { new SqlParameter("@RoomNumber", roomNumber) });

                if (dtRoom.Rows.Count == 0 || !Convert.ToBoolean(dtRoom.Rows[0]["IsAvailable"]))
                {
                    message = $"Room {roomNumber} is not available. It's already occupied.";
                    return false;
                }

                // Assign room to patient & mark room occupied
                string updateRoom = DatabaseHelper.IsPostgreSql
                    ? "UPDATE Rooms SET IsAvailable = FALSE, CurrentPatientID = @PatientID WHERE RoomNumber = @RoomNumber"
                    : "UPDATE Rooms SET IsAvailable = 0, CurrentPatientID = @PatientID WHERE RoomNumber = @RoomNumber";
                DatabaseHelper.ExecuteNonQuery(updateRoom, new[] {
                    new SqlParameter("@PatientID", patientId),
                    new SqlParameter("@RoomNumber", roomNumber)
                });

                string updatePat = "UPDATE Patients SET RoomNumber = @RoomNumber WHERE PatientID = @PatientID";
                DatabaseHelper.ExecuteNonQuery(updatePat, new[] {
                    new SqlParameter("@RoomNumber", roomNumber),
                    new SqlParameter("@PatientID", patientId)
                });

                message = $"Patient successfully checked into room {roomNumber}";
                return true;
            }
            catch (Exception ex)
            {
                message = "Database error: " + ex.Message;
                return false;
            }
        }

        public DataTable GetRoomStatuses()
        {
            EnsureRoomsSeeded();

            string query = DatabaseHelper.IsPostgreSql
                ? @"SELECT r.RoomNumber, 
                          CASE WHEN r.IsAvailable = TRUE THEN 'Available' ELSE 'Occupied' END AS Status,
                          p.PatientID, p.FullName AS PatientName
                   FROM Rooms r
                   LEFT JOIN Patients p ON r.CurrentPatientID = p.PatientID
                   ORDER BY r.RoomNumber ASC"
                : @"SELECT r.RoomNumber, 
                          CASE WHEN r.IsAvailable = 1 THEN 'Available' ELSE 'Occupied' END AS Status,
                          p.PatientID, p.FullName AS PatientName
                   FROM Rooms r
                   LEFT JOIN Patients p ON r.CurrentPatientID = p.PatientID
                   ORDER BY r.RoomNumber ASC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        // ==========================================
        // 4. BILL FOR PATIENT (Logic Case 4)
        // Room: $100, Medicine: $50, Test: $25 -> Total: $175
        // ==========================================
        public bool CalculateBill(int patientId, out double totalBill, out string invoiceDetails, out string error)
        {
            totalBill = 0.0;
            invoiceDetails = string.Empty;
            error = string.Empty;

            try
            {
                string query = "SELECT PatientID, FullName, IsDischarged, RoomNumber FROM Patients WHERE PatientID = @PatientID";
                DataTable dt = DatabaseHelper.ExecuteQuery(query, new[] { new SqlParameter("@PatientID", patientId) });

                if (dt.Rows.Count == 0 || Convert.ToBoolean(dt.Rows[0]["IsDischarged"]))
                {
                    error = "Patient not found or already discharged.";
                    return false;
                }

                string name = dt.Rows[0]["FullName"].ToString() ?? "Patient";

                double roomCost = 100.0;
                double medicine = 50.0;
                double test = 25.0;
                totalBill = roomCost + medicine + test; // $175.00

                // Update bill in database
                string updateBill = "UPDATE Patients SET BillAmount = @Bill WHERE PatientID = @PatientID";
                DatabaseHelper.ExecuteNonQuery(updateBill, new[] {
                    new SqlParameter("@Bill", totalBill),
                    new SqlParameter("@PatientID", patientId)
                });

                invoiceDetails = $"Bill for Patient ID {patientId}\n" +
                                 $"Patient Name: {name}\n" +
                                 $"Room: $100\n" +
                                 $"Medicine: $50\n" +
                                 $"Test: $25\n" +
                                 $"Total: ${totalBill:F0}";
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // ==========================================
        // 5. DISCHARGE PATIENT (Logic Case 5)
        // 1. Set doctor back to available
        // 2. Set room back to available
        // 3. Mark patient as discharged
        // ==========================================
        public bool DischargePatient(int patientId, out List<string> stepsSummary, out string message)
        {
            stepsSummary = new List<string>();
            message = string.Empty;

            try
            {
                string query = "SELECT PatientID, FullName, IsDischarged, AssignedDoctorID, RoomNumber FROM Patients WHERE PatientID = @PatientID";
                DataTable dt = DatabaseHelper.ExecuteQuery(query, new[] { new SqlParameter("@PatientID", patientId) });

                if (dt.Rows.Count == 0 || Convert.ToBoolean(dt.Rows[0]["IsDischarged"]))
                {
                    message = "Patient not found or already discharged.";
                    return false;
                }

                string patientName = dt.Rows[0]["FullName"].ToString() ?? "Patient";
                var docObj = dt.Rows[0]["AssignedDoctorID"];
                var roomObj = dt.Rows[0]["RoomNumber"];

                // 1. Set the doctor back to available
                if (docObj != DBNull.Value)
                {
                    int docId = Convert.ToInt32(docObj);
                    string freeDoc = DatabaseHelper.IsPostgreSql
                        ? "UPDATE Doctors SET IsAvailable = TRUE WHERE DoctorID = @DoctorID"
                        : "UPDATE Doctors SET IsAvailable = 1 WHERE DoctorID = @DoctorID";
                    DatabaseHelper.ExecuteNonQuery(freeDoc, new[] { new SqlParameter("@DoctorID", docId) });

                    string getSpec = "SELECT FullName, Specialization FROM Doctors WHERE DoctorID = @DoctorID";
                    DataTable dtDoc = DatabaseHelper.ExecuteQuery(getSpec, new[] { new SqlParameter("@DoctorID", docId) });
                    string spec = dtDoc.Rows.Count > 0 ? dtDoc.Rows[0]["Specialization"].ToString()?.ToLowerInvariant() ?? "specialist" : "specialist";
                    stepsSummary.Add($"{spec} specialist is now available.");
                }

                // 2. Set the room back to available
                if (roomObj != DBNull.Value)
                {
                    int roomNum = Convert.ToInt32(roomObj);
                    string freeRoom = DatabaseHelper.IsPostgreSql
                        ? "UPDATE Rooms SET IsAvailable = TRUE, CurrentPatientID = NULL WHERE RoomNumber = @RoomNumber"
                        : "UPDATE Rooms SET IsAvailable = 1, CurrentPatientID = NULL WHERE RoomNumber = @RoomNumber";
                    DatabaseHelper.ExecuteNonQuery(freeRoom, new[] { new SqlParameter("@RoomNumber", roomNum) });
                    stepsSummary.Add($"Room {roomNum} is now available.");
                }

                // 3. Mark the patient as discharged
                string markDischarged = DatabaseHelper.IsPostgreSql
                    ? "UPDATE Patients SET IsDischarged = TRUE WHERE PatientID = @PatientID"
                    : "UPDATE Patients SET IsDischarged = 1 WHERE PatientID = @PatientID";
                DatabaseHelper.ExecuteNonQuery(markDischarged, new[] { new SqlParameter("@PatientID", patientId) });

                stepsSummary.Add($"Patient {patientName} has been discharged.");

                message = string.Join("\n", stepsSummary);
                return true;
            }
            catch (Exception ex)
            {
                message = "Discharge error: " + ex.Message;
                return false;
            }
        }

        public bool DischargePatient(int patientId, out string message)
        {
            return DischargePatient(patientId, out _, out message);
        }

        // ==========================================
        // 6. PATIENT INFORMATION (Logic Case 6)
        // Shows all registered patients, Active vs Discharged
        // ==========================================
        public DataTable GetAllPatientsInfo()
        {
            string isDischargedExpr = DatabaseHelper.IsPostgreSql
                ? "CASE WHEN p.IsDischarged = TRUE THEN 'Discharged' ELSE 'Active' END"
                : "CASE WHEN p.IsDischarged = 1 THEN 'Discharged' ELSE 'Active' END";

            string isDischargedDocExpr = DatabaseHelper.IsPostgreSql
                ? "CASE WHEN p.IsDischarged = TRUE THEN 'None (Discharged)' WHEN d.FullName IS NOT NULL THEN CONCAT(d.Specialization, ' (', d.FullName, ')') ELSE 'Doctor: Not assigned' END"
                : "CASE WHEN p.IsDischarged = 1 THEN 'None (Discharged)' WHEN d.FullName IS NOT NULL THEN CONCAT(d.Specialization, ' (', d.FullName, ')') ELSE 'Doctor: Not assigned' END";

            string isDischargedRoomExpr = DatabaseHelper.IsPostgreSql
                ? "CASE WHEN p.IsDischarged = TRUE THEN 'None (Discharged)' WHEN p.RoomNumber IS NOT NULL THEN CONCAT('Room ', p.RoomNumber) ELSE 'Room: Not assigned' END"
                : "CASE WHEN p.IsDischarged = 1 THEN 'None (Discharged)' WHEN p.RoomNumber IS NOT NULL THEN CONCAT('Room ', p.RoomNumber) ELSE 'Room: Not assigned' END";

            string billExpr = DatabaseHelper.IsPostgreSql
                ? "CASE WHEN p.BillAmount > 0 THEN CONCAT('$', CAST(p.BillAmount AS NUMERIC(12,0))::TEXT) ELSE 'Bill: Not generated' END"
                : "CASE WHEN p.BillAmount > 0 THEN CONCAT('$', FORMAT(p.BillAmount, 'N0')) ELSE 'Bill: Not generated' END";

            string query = $@"SELECT p.PatientID, 
                                    p.FullName, 
                                    p.Age, 
                                    p.Disease, 
                                    {isDischargedExpr} AS Status,
                                    {isDischargedDocExpr} AS Doctor,
                                    {isDischargedRoomExpr} AS Room,
                                    {billExpr} AS Bill,
                                    p.RegisteredDate
                             FROM Patients p
                             LEFT JOIN Doctors d ON p.AssignedDoctorID = d.DoctorID
                             ORDER BY p.PatientID ASC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public List<Patient> GetActivePatientsList()
        {
            List<Patient> list = new List<Patient>();
            string dischargedCond = DatabaseHelper.IsPostgreSql ? "p.IsDischarged = FALSE" : "p.IsDischarged = 0";
            string query = $@"SELECT p.PatientID, p.FullName, p.Age, p.Disease, p.RoomNumber, p.BillAmount, 
                                    d.FullName AS DoctorName, d.Specialization AS DoctorSpec
                             FROM Patients p
                             LEFT JOIN Doctors d ON p.AssignedDoctorID = d.DoctorID
                             WHERE {dischargedCond}
                             ORDER BY p.PatientID ASC";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Patient
                {
                    PatientID = Convert.ToInt32(row["PatientID"]),
                    FullName = row["FullName"].ToString() ?? "",
                    Age = Convert.ToInt32(row["Age"]),
                    Disease = row["Disease"].ToString() ?? "",
                    RoomNumber = row["RoomNumber"] != DBNull.Value ? Convert.ToInt32(row["RoomNumber"]) : null,
                    BillAmount = Convert.ToDecimal(row["BillAmount"]),
                    AssignedDoctorName = row["DoctorName"]?.ToString(),
                    AssignedDoctorSpecialty = row["DoctorSpec"]?.ToString()
                });
            }
            return list;
        }

        public DataTable GetAllPatients()
        {
            return GetAllPatientsInfo();
        }

        public List<Patient> GetPatientsList()
        {
            return GetActivePatientsList();
        }

        public DataTable SearchPatients(string keyword, string status = "All")
        {
            string isDischargedExpr = DatabaseHelper.IsPostgreSql
                ? "CASE WHEN p.IsDischarged = TRUE THEN 'Discharged' ELSE 'Active' END"
                : "CASE WHEN p.IsDischarged = 1 THEN 'Discharged' ELSE 'Active' END";

            string isDischargedDocExpr = DatabaseHelper.IsPostgreSql
                ? "CASE WHEN p.IsDischarged = TRUE THEN 'None (Discharged)' WHEN d.FullName IS NOT NULL THEN CONCAT(d.Specialization, ' (', d.FullName, ')') ELSE 'Doctor: Not assigned' END"
                : "CASE WHEN p.IsDischarged = 1 THEN 'None (Discharged)' WHEN d.FullName IS NOT NULL THEN CONCAT(d.Specialization, ' (', d.FullName, ')') ELSE 'Doctor: Not assigned' END";

            string isDischargedRoomExpr = DatabaseHelper.IsPostgreSql
                ? "CASE WHEN p.IsDischarged = TRUE THEN 'None (Discharged)' WHEN p.RoomNumber IS NOT NULL THEN CONCAT('Room ', p.RoomNumber) ELSE 'Room: Not assigned' END"
                : "CASE WHEN p.IsDischarged = 1 THEN 'None (Discharged)' WHEN p.RoomNumber IS NOT NULL THEN CONCAT('Room ', p.RoomNumber) ELSE 'Room: Not assigned' END";

            string billExpr = DatabaseHelper.IsPostgreSql
                ? "CASE WHEN p.BillAmount > 0 THEN CONCAT('$', CAST(p.BillAmount AS NUMERIC(12,0))::TEXT) ELSE 'Bill: Not generated' END"
                : "CASE WHEN p.BillAmount > 0 THEN CONCAT('$', FORMAT(p.BillAmount, 'N0')) ELSE 'Bill: Not generated' END";

            string query = $@"SELECT p.PatientID, 
                                    p.FullName, 
                                    p.Age, 
                                    p.Disease, 
                                    {isDischargedExpr} AS Status,
                                    {isDischargedDocExpr} AS Doctor,
                                    {isDischargedRoomExpr} AS Room,
                                    {billExpr} AS Bill,
                                    p.RegisteredDate
                             FROM Patients p
                             LEFT JOIN Doctors d ON p.AssignedDoctorID = d.DoctorID
                             WHERE 1=1 ";

            List<SqlParameter> parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (p.FullName LIKE @Keyword OR p.Disease LIKE @Keyword OR CAST(p.PatientID AS VARCHAR) LIKE @Keyword)";
                parameters.Add(new SqlParameter("@Keyword", $"%{keyword.Trim()}%"));
            }

            if (status == "Active")
            {
                query += DatabaseHelper.IsPostgreSql ? " AND p.IsDischarged = FALSE" : " AND p.IsDischarged = 0";
            }
            else if (status == "Discharged")
            {
                query += DatabaseHelper.IsPostgreSql ? " AND p.IsDischarged = TRUE" : " AND p.IsDischarged = 1";
            }

            query += " ORDER BY p.PatientID ASC";
            return DatabaseHelper.ExecuteQuery(query, parameters.ToArray());
        }

        public bool DeletePatient(int patientId)
        {
            string query = "DELETE FROM Patients WHERE PatientID = @PatientID";
            SqlParameter[] parameters = new[] { new SqlParameter("@PatientID", patientId) };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Gets availability count of doctors for Heart, Lung, Cancer, and General.
        /// </summary>
        public Dictionary<string, bool> GetDoctorSpecialtyAvailability()
        {
            var dict = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase)
            {
                { "heart", false },
                { "lung", false },
                { "cancer", false },
                { "general", false }
            };

            try
            {
                string isAvailCond = DatabaseHelper.IsPostgreSql ? "IsAvailable = TRUE AND IsActive = TRUE" : "IsAvailable = 1 AND IsActive = 1";
                string query = $"SELECT LOWER(Specialization) AS Spec, COUNT(1) AS AvailCount FROM Doctors WHERE {isAvailCond} GROUP BY LOWER(Specialization)";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                foreach (DataRow row in dt.Rows)
                {
                    string sp = row["Spec"]?.ToString() ?? "";
                    int count = Convert.ToInt32(row["AvailCount"]);
                    if (dict.ContainsKey(sp) && count > 0)
                    {
                        dict[sp] = true;
                    }
                }
            }
            catch { }

            return dict;
        }
    }
}
