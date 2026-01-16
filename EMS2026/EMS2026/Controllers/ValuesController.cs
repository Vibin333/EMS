using EMS2026.Dtos;
using EMS2026.Model;
using EMS2026.Repository;
using Microsoft.AspNetCore.Mvc;

namespace EMS2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;

        public EmployeesController(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        // GET: api/Employees
        [HttpGet]
        public async Task<ActionResult<List<EmployeeListDto>>> GetAllEmployees()
        {
            var employees = await _repo.GetAllEmployees();

            // Convert Entity -> DTO
            var result = employees.Select(e => new EmployeeListDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Department = e.Department
            }).ToList();

            return Ok(result);
        }

        // GET: api/Employees/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeResponseDto>> GetEmployeeById(int id)
        {
            var employee = await _repo.GetEmployeeById(id);

            if (employee == null)
                return NotFound("Employee not found");

            var result = new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department,
                Salary = employee.Salary,
                CreatedOn = employee.CreatedOn
            };

            return Ok(result);
        }

        // POST: api/Employees
        [HttpPost]
        public async Task<ActionResult<EmployeeResponseDto>> CreateEmployee(CreateEmployeeDto dto)
        {
            // DTO -> Entity
            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary,
                CreatedOn = DateTime.UtcNow
            };

            var created = await _repo.CreateNewEmployee(employee);

            if (created == null)
                return Conflict("Email already exists");

            // Entity -> Response DTO
            var result = new EmployeeResponseDto
            {
                Id = created.Id,
                Name = created.Name,
                Email = created.Email,
                Department = created.Department,
                Salary = created.Salary,
                CreatedOn = created.CreatedOn
            };

            return CreatedAtAction(nameof(GetEmployeeById), new { id = created.Id }, result);
        }

        // PUT: api/Employees/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid employee id");

            // DTO -> Entity
            var employee = new Employee
            {
                Id = id, // important
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary
                // Don't change CreatedOn during update
            };

            var updated = await _repo.UpdateEmployee(id, employee);

            if (!updated)
                return Conflict("Update failed (employee not found OR email already exists)");

            return Ok("Employee updated successfully");
        }

        // DELETE: api/Employees/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var deleted = await _repo.DeleteEmployee(id);

            if (!deleted)
                return NotFound("Employee not found");

            return Ok("Employee deleted successfully");
        }
    }
}
