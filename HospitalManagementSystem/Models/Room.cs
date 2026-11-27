namespace HospitalManagementSystem.Models
{
    public class Room
    {
        public int RoomNumber { get; set; } // 101 - 110
        public bool IsAvailable { get; set; } = true;
        public int? CurrentPatientID { get; set; }
        public string? PatientName { get; set; }

        public string Status => IsAvailable ? "Available" : "Occupied";
    }
}

