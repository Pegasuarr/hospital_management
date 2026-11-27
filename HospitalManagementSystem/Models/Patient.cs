using System;

namespace HospitalManagementSystem.Models
{
    public class Patient
    {
        public int PatientID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; } = 25;
        public string Disease { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-25);
        public string Gender { get; set; } = "Male";
        public string PhoneNumber { get; set; } = string.Empty;
        public string BloodGroup { get; set; } = "O+";
        public string? Address { get; set; }
        public string? EmergencyContact { get; set; }
        
        // Hospital Logic Fields
        public int? AssignedDoctorID { get; set; }
        public string? AssignedDoctorName { get; set; }
        public string? AssignedDoctorSpecialty { get; set; }
        public int? RoomNumber { get; set; } // 101 - 110
        public decimal BillAmount { get; set; } = 0.0m;
        public bool IsDischarged { get; set; } = false;

        public DateTime RegisteredDate { get; set; } = DateTime.Now;

        // Display Helpers
        public string DisplayText => $"#{PatientID} - {FullName} (Age: {Age}, {Disease})";
        public string StatusText => IsDischarged ? "Discharged" : "Active";
        public string DoctorDisplay => !string.IsNullOrEmpty(AssignedDoctorName) ? $"{AssignedDoctorName} ({AssignedDoctorSpecialty})" : "Not assigned";
        public string RoomDisplay => RoomNumber.HasValue && RoomNumber.Value > 0 ? $"Room {RoomNumber.Value}" : "Not assigned";
        public string BillDisplay => BillAmount > 0 ? $"${BillAmount:F2}" : "Not generated";
    }
}
