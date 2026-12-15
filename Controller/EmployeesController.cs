using EmployeeManagementAPI.Model;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private static List<Employee> employees = new()
        {
            new Employee
            {
                Id = 1,
                Name = "Rahul Sharma",
                Department = "IT",
                Designation = "Software Developer",
                Salary = 65000,
                Email = "rahul@company.com"
            },
            new Employee
            {
                Id = 2,
                Name = "Priya Patel",
                Department = "HR",
                Designation = "HR Manager",
                Salary = 75000,
                Email = "priya@company.com"
            },
            new Employee
            {
                Id = 3,
                Name = "Amit Kumar",
                Department = "Finance",
                Designation = "Accountant",
                Salary = 55000,
                Email = "amit@company.com"
            }
        };

        // GET: api/employees
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            return Ok(employees);
        }

        // GET: api/employees/1
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = employees.FirstOrDefault(x => x.Id == id);

            if (employee == null)
            {
                return NotFound("Employee not found.");
            }

            return Ok(employee);
        }

        // POST: api/employees
        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            employee.Id = employees.Any()
                ? employees.Max(x => x.Id) + 1
                : 1;

            employees.Add(employee);

            return CreatedAtAction(
                nameof(GetEmployeeById),
                new { id = employee.Id },
                employee);
        }

        // PUT: api/employees/1
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, Employee updatedEmployee)
        {
            var employee = employees.FirstOrDefault(x => x.Id == id);

            if (employee == null)
            {
                return NotFound("Employee not found.");
            }

            employee.Name = updatedEmployee.Name;
            employee.Department = updatedEmployee.Department;
            employee.Designation = updatedEmployee.Designation;
            employee.Salary = updatedEmployee.Salary;
            employee.Email = updatedEmployee.Email;

            return Ok(employee);
        }

        // DELETE: api/employees/1
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = employees.FirstOrDefault(x => x.Id == id);

            if (employee == null)
            {
                return NotFound("Employee not found.");
            }

            employees.Remove(employee);

            return Ok("Employee deleted successfully.");
        }
    }
}