using System;

namespace HospitalManagementSystem.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Admin";
    }

    public class Doctor
    {
        public int DoctorID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;

        public override string ToString() => $"{FullName} ({Specialization})";
    }

    public class Patient
    {
        public int PatientID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = "Male";
        public string Phone { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";

        public override string ToString() => $"{FullName} (#{PatientID})";
    }

    public class Appointment
    {
        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = "Scheduled";
    }
}
