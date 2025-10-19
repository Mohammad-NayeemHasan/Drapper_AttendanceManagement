using Dapper;
using Drapper_Attendance.Models;
using Microsoft.Data.SqlClient;

namespace AttandanceSummary.Repositories
{
    public class DepartmentRepository
    {
        private readonly IConfiguration _config;

        public DepartmentRepository(IConfiguration config)
        {
            _config = config;
        }

        private SqlConnection GetConnection()
            => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        // Get all departments
        public async Task<IEnumerable<Department>> GetDepartmentsAsync()
        {
            using var conn = GetConnection();
            return await conn.QueryAsync<Department>(
                "sp_GetDepartments", 
                commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}
