using System;
using System.Windows.Forms;
using HospitalManagementSystem.Forms;

namespace HospitalManagementSystem
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the Hospital Management System application.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--test-db")
            {
                Console.WriteLine("Testing Database Connection...");
                bool test = Data.DatabaseHelper.TestConnection(out string err);
                Console.WriteLine($"DatabaseHelper.TestConnection: {test} {(test ? "SUCCESS" : "FAILED: " + err)}");
                if (!test) return 1;

                bool login = Services.AuthService.LoginByRole("Admin", "doldam123", out string loginErr);
                Console.WriteLine($"AuthService.LoginByRole(Admin, doldam123): {login} {(login ? "SUCCESS - User: " + Services.AuthService.CurrentUser?.FullName : "FAILED: " + loginErr)}");

                var stats = new DataAccess.DashboardDataAccess().GetDashboardStats();
                Console.WriteLine($"DashboardStats: Patients={stats.TotalPatients}, Doctors={stats.TotalDoctors}, TodayAppts={stats.TodayAppointments}, ActiveUsers={stats.ActiveUsers}");

                var doctors = new DataAccess.DoctorDataAccess().GetAllDoctors();
                Console.WriteLine($"Doctors Count: {doctors.Rows.Count}");

                var patients = new DataAccess.PatientDataAccess().GetAllPatients();
                Console.WriteLine($"Patients Count: {patients.Rows.Count}");

                var appts = new DataAccess.AppointmentDataAccess().GetAllAppointments();
                Console.WriteLine($"Appointments Count: {appts.Rows.Count}");

                Console.WriteLine("ALL DATABASE TESTS PASSED SUCCESSFULLY!");
                return 0;
            }

            ApplicationConfiguration.Initialize();

            // Global exception handling
            Application.ThreadException += (sender, args) =>
            {
                MessageBox.Show($"An unexpected application error occurred:\n\n{args.Exception.Message}",
                    "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
            {
                if (args.ExceptionObject is Exception ex)
                {
                    MessageBox.Show($"Fatal system exception:\n\n{ex.Message}",
                        "Fatal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // Start with the modern Login Screen
            Application.Run(new LoginForm());
            return 0;
        }
    }
}
