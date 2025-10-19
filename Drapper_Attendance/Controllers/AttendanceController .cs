using AttandanceSummary.Repositories;
using Drapper_Attendance.Models;
using Microsoft.AspNetCore.Mvc;

namespace Drapper_Attendance.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly EmployeeRepository _employeeRepo;

        public AttendanceController(IConfiguration config)
        {
            _employeeRepo = new EmployeeRepository(config);
        }

     
        public async Task<IActionResult> Create()
        {
            var employees = await _employeeRepo.GetEmployeesAsync();
            ViewBag.Employees = employees;
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(List<AddAttendanceRequest> records)
        {
            if (records == null || records.Count == 0)
            {
                TempData["Error"] = "No attendance data submitted.";
                return RedirectToAction("Create");
            }

            await _employeeRepo.AddAttendanceAsync(records);
            TempData["Success"] = "Attendance successfully saved!";
            return RedirectToAction("Create");
        }
    }
}
