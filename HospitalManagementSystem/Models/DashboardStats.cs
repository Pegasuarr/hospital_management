using System;
using System.Collections.Generic;

namespace HospitalManagementSystem.Models
{
    public class DashboardStats
    {
        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalAppointments { get; set; }
        public int TodayAppointments { get; set; }
        public int TotalMedicalRecords { get; set; }
        public int ActiveUsers { get; set; }

        public List<ChartDataPoint> MonthlyAppointments { get; set; } = new();
        public List<ChartDataPoint> DepartmentWorkload { get; set; } = new();
    }

    public class ChartDataPoint
    {
        public string Label { get; set; } = string.Empty;
        public int Value { get; set; }

        public ChartDataPoint() { }
        public ChartDataPoint(string label, int value)
        {
            Label = label;
            Value = value;
        }
    }
}

