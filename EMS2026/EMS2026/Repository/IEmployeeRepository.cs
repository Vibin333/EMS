using EMS2026.Model;

namespace EMS2026.Repository
{
    public interface IEmployeeRepository
    {
        // Define method signatures for employee data operations
        public Task<List<Employee>> GetAllEmployees();
        public Task<Employee?> GetEmployeeById(int id);
        public Task<Employee?> CreateNewEmployee(Employee employee);
        public Task<bool> UpdateEmployee(int id,Employee employee);
        public Task<bool> DeleteEmployee(int id);
    }
}
