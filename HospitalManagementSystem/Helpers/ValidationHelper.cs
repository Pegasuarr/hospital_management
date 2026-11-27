using System;
using System.Text.RegularExpressions;

namespace HospitalManagementSystem.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsNotEmpty(string? value, string fieldName, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                errorMessage = $"{fieldName} is required and cannot be empty.";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }

        public static bool IsValidEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return true; // Optional field
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }

        public static bool IsValidPhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            // Matches numbers, hyphens, plus signs, brackets, spaces (min 7 chars)
            string pattern = @"^[0-9\+\-\s\(\)]{7,20}$";
            return Regex.IsMatch(phone, pattern);
        }
    }
}

