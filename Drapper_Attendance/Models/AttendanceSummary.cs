namespace Drapper_Attendance.Models
{
    public class AttendanceSummary
    {
        public int EmployeeID { get; set; }
        public string Name { get; set; } = null!;
        public int TotalPresent { get; set; }
        public int TotalAbsent { get; set; }
    }
}
