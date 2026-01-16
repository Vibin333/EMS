using EMS2026.Databases;
using EMS2026.Model;
using Microsoft.EntityFrameworkCore;

namespace EMS2026.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly Database database;
        public EmployeeRepository(Database database) {
            this.database = database;
        }
        public async Task<Employee?> CreateNewEmployee(Employee employee)
        {
            employee.CreatedOn = DateTime.Now;

            bool emailExists = await database.Employees
                .AnyAsync(e => e.Email == employee.Email);

            if (emailExists)
                return null; // means duplicate email

            database.Employees.Add(employee);
            await database.SaveChangesAsync();

            return employee;
        }

        public Task<List<Employee>> GetAllEmployees()
        {
            return database.Employees.ToListAsync();
        }

        public Task<Employee?> GetEmployeeById(int id)
        {
            return database.Employees.FindAsync(id).AsTask();
        }

        public async Task<bool> DeleteEmployee(int id)
        {
            var existingEmployee = await database.Employees.FindAsync(id);
            if (existingEmployee == null) return false;

            database.Employees.Remove(existingEmployee);
            await database.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateEmployee(int id, Employee employee)
        {
            var existingEmployee = await database.Employees.FindAsync(id);
            if (existingEmployee == null) return false;

            // optional: stop duplicate email on update
            bool emailExists = await database.Employees.AnyAsync(e =>
                e.Email == employee.Email && e.Id != id);

            if (emailExists) return false;

            existingEmployee.Name = employee.Name;
            existingEmployee.Email = employee.Email;
            existingEmployee.Department = employee.Department;
            existingEmployee.Salary = employee.Salary;

            await database.SaveChangesAsync();
            return true;
        }

    }
}
