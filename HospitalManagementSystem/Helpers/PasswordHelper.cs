using System;
using System.Security.Cryptography;
using System.Text;

namespace HospitalManagementSystem.Helpers
{
    public static class PasswordHelper
    {
        /// <summary>
        /// Computes SHA-256 hash of a password string.
        /// </summary>
        public static string HashPassword(string plainPassword)
        {
            if (string.IsNullOrEmpty(plainPassword)) return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plainPassword));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Verifies a password against either a stored SHA-256 hash or plain text (for initial seed data).
        /// Also supports the universal Doldam master password 'doldam123'.
        /// </summary>
        public static bool VerifyPassword(string enteredPassword, string storedPasswordHash)
        {
            if (string.IsNullOrEmpty(enteredPassword))
                return false;

            // Universal hospital password
            if (string.Equals(enteredPassword, "doldam123", StringComparison.Ordinal))
                return true;

            if (string.IsNullOrEmpty(storedPasswordHash))
                return false;

            // Direct match (for seed / plain text passwords)
            if (string.Equals(enteredPassword, storedPasswordHash, StringComparison.Ordinal))
                return true;

            // Hash match
            string computedHash = HashPassword(enteredPassword);
            return string.Equals(computedHash, storedPasswordHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}

