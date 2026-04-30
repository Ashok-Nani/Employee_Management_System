using Microsoft.AspNetCore.Mvc;
using EMS_API.Data;
using EMS_API.Models;

namespace EMS_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _context;

    public EmployeesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/employees
    [HttpGet]
    public IActionResult GetEmployees()
    {
        var employees = _context.Employees.ToList();
        return Ok(employees);
    }

    // GET: api/employees/dashboard
    [HttpGet("dashboard")]
    public IActionResult GetDashboard()
    {
        var employees = _context.Employees.ToList();
        var total = employees.Count;
        var active = employees.Count(e => e.Status == "Active");
        var inactive = employees.Count(e => e.Status == "Inactive");
        var departments = employees.Select(e => e.Department).Distinct().Count();

        return Ok(new
        {
            totalEmployees = total,
            activeEmployees = active,
            inactiveEmployees = inactive,
            totalDepartments = departments
        });
    }

    // GET: api/employees/{id}
    [HttpGet("{id}")]
    public IActionResult GetEmployeeById(int id)
    {
        var employee = _context.Employees.Find(id);
        if (employee == null)
            return NotFound(new { message = "Employee not found" });
        return Ok(employee);
    }

    // POST: api/employees
    [HttpPost]
    public IActionResult CreateEmployee([FromBody] Employee newEmployee)
    {
        // Validate required fields
        if (string.IsNullOrEmpty(newEmployee.FirstName) || string.IsNullOrEmpty(newEmployee.LastName))
        {
            return BadRequest(new { message = "First name and last name are required" });
        }

        // Check if email exists
        if (_context.Employees.Any(e => e.Email == newEmployee.Email))
        {
            return Conflict(new { field = "email", message = "Email already exists" });
        }

        // Set timestamps
        newEmployee.CreatedAt = DateTime.Now;
        newEmployee.UpdatedAt = DateTime.Now;
        
        _context.Employees.Add(newEmployee);
        _context.SaveChanges();
        
        return Ok(newEmployee);
    }

    // PUT: api/employees/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateEmployee(int id, [FromBody] Employee updatedEmployee)
    {
        // Find existing employee
        var employee = _context.Employees.Find(id);
        if (employee == null)
            return NotFound(new { message = "Employee not found" });

        // Check if email exists for another employee
        if (_context.Employees.Any(e => e.Email == updatedEmployee.Email && e.Id != id))
        {
            return Conflict(new { field = "email", message = "Email already exists" });
        }

        // Update all fields
        employee.FirstName = updatedEmployee.FirstName;
        employee.LastName = updatedEmployee.LastName;
        employee.Email = updatedEmployee.Email;
        employee.Phone = updatedEmployee.Phone;
        employee.Department = updatedEmployee.Department;
        employee.Designation = updatedEmployee.Designation;
        employee.Salary = updatedEmployee.Salary;
        employee.JoinDate = updatedEmployee.JoinDate;
        employee.Status = updatedEmployee.Status;
        employee.UpdatedAt = DateTime.Now;

        _context.SaveChanges();
        return Ok(employee);
    }

    // DELETE: api/employees/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteEmployee(int id)
    {
        var employee = _context.Employees.Find(id);
        if (employee == null)
            return NotFound(new { message = "Employee not found" });

        _context.Employees.Remove(employee);
        _context.SaveChanges();
        return Ok(new { message = "Employee deleted successfully" });
    }
}