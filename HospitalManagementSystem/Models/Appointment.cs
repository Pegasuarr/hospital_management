using System;

namespace HospitalManagementSystem.Models
{
    public class Appointment
    {
        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public DateTime AppointmentDateTime { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Scheduled"; // 'Scheduled', 'Completed', 'Cancelled'
        public string? Reason { get; set; }

        // Joined / Display properties
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string DoctorSpecialization { get; set; } = string.Empty;
        public string PatientPhone { get; set; } = string.Empty;
    }
}
