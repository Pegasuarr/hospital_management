using System;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Helpers;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public static class AuthService
    {
        public static User? CurrentUser { get; private set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static bool IsAdmin => CurrentUser?.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true
                                   || CurrentUser?.Role.Equals("Administrator", StringComparison.OrdinalIgnoreCase) == true;
        public static bool IsDoctor => CurrentUser?.Role.Equals("Doctor", StringComparison.OrdinalIgnoreCase) == true;
        public static bool IsNurse => CurrentUser?.Role.Equals("Nurse", StringComparison.OrdinalIgnoreCase) == true;
        public static bool IsReceptionist => CurrentUser?.Role.Equals("Receptionist", StringComparison.OrdinalIgnoreCase) == true;
        public static bool IsManager => CurrentUser?.Role.Equals("Manager", StringComparison.OrdinalIgnoreCase) == true;

        private static readonly UserDataAccess _userDataAccess = new UserDataAccess();

        public static bool Login(string username, string password, string role, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(username))
            {
                errorMessage = "Please enter your username.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Please enter your password.";
                return false;
            }

            try
            {
                User? user = _userDataAccess.Authenticate(username.Trim(), role);
                if (user == null)
                {
                    // If user record is missing, sync default users across all roles and re-check
                    DoctorDataAccess.EnsureDrRomanticRoster(force: true);
                    user = _userDataAccess.Authenticate(username.Trim(), role);
                }

                if (user == null)
                {
                    errorMessage = $"No active account found for '{username.Trim()}' with role '{role}'.";
                    return false;
                }

                if (!PasswordHelper.VerifyPassword(password, user.Password))
                {
                    errorMessage = "Invalid password. Please check your credentials.";
                    return false;
                }

                CurrentUser = user;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Database connection error: {ex.Message}";
                return false;
            }
        }

        public static bool LoginByRole(string role, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Please enter the password.";
                return false;
            }

            try
            {
                User? user = _userDataAccess.GetUserByRole(role);
                if (user == null)
                {
                    DoctorDataAccess.EnsureDrRomanticRoster(force: true);
                    user = _userDataAccess.GetUserByRole(role);
                }

                if (user == null)
                {
                    string fallbackUser = role.ToLower();
                    string fallbackName = role == "Admin" ? "Chief Jang Gi-tae (Admin)" :
                                          role == "Doctor" ? "Master Kim (Chief Surgeon)" :
                                          role == "Nurse" ? "Chief Head Nurse Oh Myung-sim" :
                                          role == "Manager" ? "Director Dr. Park Min-guk" :
                                          "Medical Receptionist Lee Jung-ah";

                    user = new User
                    {
                        UserID = 1,
                        Username = fallbackUser,
                        FullName = fallbackName,
                        Role = role,
                        IsActive = true
                    };
                }

                if (!PasswordHelper.VerifyPassword(password, user.Password))
                {
                    errorMessage = "Invalid password. Please check your credentials.";
                    return false;
                }

                CurrentUser = user;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Database connection error: {ex.Message}";
                return false;
            }
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
