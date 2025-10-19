using AttandanceSummary.Repositories;
using Drapper_Attendance.Models;
using Microsoft.AspNetCore.Mvc;

namespace Drapper_Attendance.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeRepository _employeeRepo;
        private readonly DepartmentRepository _departmentRepo;

        public EmployeeController(IConfiguration config)
        {
            _employeeRepo = new EmployeeRepository(config);
            _departmentRepo = new DepartmentRepository(config);
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _employeeRepo.GetEmployeesAsync();
            return View(employees);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Departments = await _departmentRepo.GetDepartmentsAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AddEmployeeRequest req)
        {
            if (ModelState.IsValid)
            {
                await _employeeRepo.AddEmployeeAsync(req);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Departments = await _departmentRepo.GetDepartmentsAsync();
            return View(req);
        }

        public async Task<IActionResult> AttendanceSummary(DateTime? start, DateTime? end)
        {
            if (!start.HasValue || !end.HasValue)
            {
                start = DateTime.Now.AddDays(-30);
                end = DateTime.Now;
            }
            var summary = await _employeeRepo.GetAttendanceAsync(start.Value, end.Value);
            return View(summary);
        }
    }
}
