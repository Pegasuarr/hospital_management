namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        public int DoctorID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string KoreanName { get; set; } = string.Empty;
        public string Gender { get; set; } = "Male";
        public string Specialization { get; set; } = string.Empty; // "Heart", "Lung", "Cancer", "General"
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? RoomNumber { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsAvailable { get; set; } = true; // Doctor availability for assignments
        public string? PhotoPath { get; set; }

        // Formatted display for ComboBoxes & Appointment Selection
        public string DisplayText
        {
            get
            {
                return $"{FullName} - {Specialization} Specialist [{(IsAvailable ? "Available" : "Assigned/Busy")}]";
            }
        }
    }
}
