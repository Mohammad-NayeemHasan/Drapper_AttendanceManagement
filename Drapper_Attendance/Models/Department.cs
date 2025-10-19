using System.ComponentModel.DataAnnotations;

namespace Drapper_Attendance.Models
{
    public class Department
    {
        [Key]
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; }
    }
}
