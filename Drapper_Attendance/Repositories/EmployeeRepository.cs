using Dapper;
using Drapper_Attendance.Models;
using Microsoft.Data.SqlClient;


namespace AttandanceSummary.Repositories
{

    public class EmployeeRepository
    {
        private readonly IConfiguration _config;

        public EmployeeRepository(IConfiguration config)
        {
            _config = config;
        }

        private SqlConnection GetConnection()
            => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        // Get Employees
        public async Task<IEnumerable<Employee>> GetEmployeesAsync()
        {
            using var conn = GetConnection();
            return await conn.QueryAsync<Employee>(
                "sp_GetEmployees",
                commandType: System.Data.CommandType.StoredProcedure);
        }

        // Add Employee
        public async Task<int> AddEmployeeAsync(AddEmployeeRequest req)
        {
            using var conn = GetConnection();
            return await conn.ExecuteAsync(
                "sp_AddEmployee",
                new {req.Name, req.DepartmentID, req.JoinDate, req.Salary },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        // Get Attendance Summary
        public async Task<IEnumerable<AttendanceSummary>> GetAttendanceAsync(DateTime start, DateTime end)
        {
            using var conn = GetConnection();
            return await conn.QueryAsync<AttendanceSummary>(
                "sp_GetEmployeeAttendance",
                new { StartDate = start, EndDate = end },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        // Add Multiple Attendance
        public async Task<int> AddAttendanceAsync(IEnumerable<AddAttendanceRequest> records)
        {
            using var conn = GetConnection();

            // Create DataTable for TVP
            var table = new System.Data.DataTable();
            table.Columns.Add("EmployeeID", typeof(int));
            table.Columns.Add("AttendanceDate", typeof(DateTime));
            table.Columns.Add("Status", typeof(string));

            foreach (var r in records)
                table.Rows.Add(r.EmployeeID, r.AttendanceDate, r.Status);

            var param = new DynamicParameters();
            param.Add("@AttendanceRecords", table.AsTableValuedParameter("AttendanceTableType"));

            return await conn.ExecuteAsync(
                "sp_AddAttendance",
                param,
                commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}
