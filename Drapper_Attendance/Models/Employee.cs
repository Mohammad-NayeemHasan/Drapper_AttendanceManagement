using System.ComponentModel.DataAnnotations;

namespace Drapper_Attendance.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; }
        [Required, StringLength(50)]
        public string Name { get; set; } = null!;
        [Required, StringLength(50)]
        public string DepartmentName { get; set; } = null!;
        public DateTime JoinDate { get; set; }
        public decimal Salary { get; set; }
    }
}
