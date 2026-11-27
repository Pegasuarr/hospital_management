using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using HospitalManagementSystem.Data;

namespace HospitalManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtConnectionString.Text = DatabaseHelper.ConnectionString;
            Log("Application started. Visual Studio WinForms + ADO.NET initialized.");
            Log("Ready to test database connection.");
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            DatabaseHelper.ConnectionString = txtConnectionString.Text.Trim();
            Log("Testing connection with connection string: " + DatabaseHelper.ConnectionString);

            if (DatabaseHelper.TestConnection(out string errorMessage))
            {
                lblStatus.Text = "Status: Connected successfully!";
                lblStatus.ForeColor = Color.DarkGreen;
                Log("[SUCCESS] Connection to SQL Server established successfully!");
                MessageBox.Show("Connected to SQL Server successfully!", "Connection Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblStatus.Text = "Status: Connection Failed!";
                lblStatus.ForeColor = Color.Red;
                Log("[ERROR] Failed to connect: " + errorMessage);
                MessageBox.Show("Could not connect to SQL Server:\n\n" + errorMessage, "Connection Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTestCRUD_Click(object sender, EventArgs e)
        {
            DatabaseHelper.ConnectionString = txtConnectionString.Text.Trim();
            Log("--- Starting Phase 1 CRUD Test ---");

            try
            {
                // 1. CREATE (INSERT)
                string insertQuery = @"INSERT INTO Patients (FullName, DateOfBirth, Gender, PhoneNumber, Address, EmergencyContact)
                                       VALUES (@FullName, @DOB, @Gender, @Phone, @Address, @Emergency);
                                       SELECT SCOPE_IDENTITY();";

                SqlParameter[] insertParams = new SqlParameter[]
                {
                    new SqlParameter("@FullName", "Test Patient Alpha"),
                    new SqlParameter("@DOB", new DateTime(1990, 5, 15)),
                    new SqlParameter("@Gender", "Male"),
                    new SqlParameter("@Phone", "012-345-6789"),
                    new SqlParameter("@Address", "123 Medical Way, Health City"),
                    new SqlParameter("@Emergency", "098-765-4321")
                };

                object? newIdObj = DatabaseHelper.ExecuteScalar(insertQuery, insertParams);
                int newPatientId = Convert.ToInt32(newIdObj);
                Log($"[1. CREATE] Inserted test patient with Generated ID: {newPatientId}");

                // 2. READ (SELECT)
                string selectQuery = "SELECT TOP 10 PatientID, FullName, DateOfBirth, Gender, PhoneNumber, RegisteredDate FROM Patients ORDER BY PatientID DESC";
                DataTable dt = DatabaseHelper.ExecuteQuery(selectQuery);
                dgvTest.DataSource = dt;
                Log($"[2. READ] Loaded {dt.Rows.Count} patient records into DataGridView.");

                // 3. UPDATE
                string updateQuery = "UPDATE Patients SET PhoneNumber = @NewPhone WHERE PatientID = @PatientID";
                SqlParameter[] updateParams = new SqlParameter[]
                {
                    new SqlParameter("@NewPhone", "999-888-7777"),
                    new SqlParameter("@PatientID", newPatientId)
                };
                int rowsUpdated = DatabaseHelper.ExecuteNonQuery(updateQuery, updateParams);
                Log($"[3. UPDATE] Updated Patient ID {newPatientId}. Rows affected: {rowsUpdated}");

                // Refresh DataGridView after update
                dgvTest.DataSource = DatabaseHelper.ExecuteQuery(selectQuery);

                // 4. DELETE (Cleanup)
                string deleteQuery = "DELETE FROM Patients WHERE PatientID = @PatientID";
                SqlParameter[] deleteParams = new SqlParameter[]
                {
                    new SqlParameter("@PatientID", newPatientId)
                };
                int rowsDeleted = DatabaseHelper.ExecuteNonQuery(deleteQuery, deleteParams);
                Log($"[4. DELETE] Cleaned up Patient ID {newPatientId}. Rows affected: {rowsDeleted}");

                // Refresh DataGridView after delete
                dgvTest.DataSource = DatabaseHelper.ExecuteQuery(selectQuery);

                Log("[SUCCESS] CRUD operations completed successfully using ADO.NET!");
                lblStatus.Text = "Status: CRUD Test Passed!";
                lblStatus.ForeColor = Color.DarkGreen;
                MessageBox.Show("Phase 1 CRUD operations tested and verified successfully!", "CRUD Test Succeeded", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Status: CRUD Test Failed!";
                lblStatus.ForeColor = Color.Red;
                Log("[CRUD ERROR] " + ex.Message);
                MessageBox.Show("Error running CRUD test:\n\n" + ex.Message, "CRUD Test Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Log(string message)
        {
            string logEntry = $"[{DateTime.Now:HH:mm:ss}] {message}";
            lstLog.Items.Add(logEntry);
            lstLog.TopIndex = lstLog.Items.Count - 1; // Auto scroll
        }
    }
}
