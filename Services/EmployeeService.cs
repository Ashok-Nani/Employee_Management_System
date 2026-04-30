using Microsoft.EntityFrameworkCore;
using EMS_API.Data;
using EMS_API.Models;
using EMS_API.DTOs;

namespace EMS_API.Services;

// ================================================================
// INTERFACE
// ================================================================
public interface IEmployeeService
{
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<PagedResultDto<EmployeeDto>> GetPagedAsync(
        string? search, string? department, string? status,
        string? sortBy, string? sortDir, int page, int pageSize);
    Task<DashboardDto> GetDashboardAsync();
    Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto);
    Task<EmployeeDto?> UpdateAsync(int id, UpdateEmployeeDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
}

// ================================================================
// IMPLEMENTATION
// ================================================================
public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _context;

    public EmployeeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return null;
        
        return new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            Department = employee.Department,
            Designation = employee.Designation,
            Salary = employee.Salary,
            JoinDate = employee.JoinDate,
            Status = employee.Status
        };
    }

    public async Task<PagedResultDto<EmployeeDto>> GetPagedAsync(
        string? search, string? department, string? status,
        string? sortBy, string? sortDir, int page, int pageSize)
    {
        var query = _context.Employees.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();
            query = query.Where(e => 
                (e.FirstName + " " + e.LastName).ToLower().Contains(search) ||
                e.Email.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(department) && department != "all")
        {
            query = query.Where(e => e.Department == department);
        }

        if (!string.IsNullOrWhiteSpace(status) && status != "all")
        {
            query = query.Where(e => e.Status == status);
        }

        var totalCount = await query.CountAsync();

        sortBy = sortBy?.ToLower() ?? "name";
        sortDir = sortDir?.ToLower() ?? "asc";

        if (sortBy == "salary")
        {
            if (sortDir == "asc")
                query = query.OrderBy(e => e.Salary);
            else
                query = query.OrderByDescending(e => e.Salary);
        }
        else if (sortBy == "joindate")
        {
            if (sortDir == "asc")
                query = query.OrderBy(e => e.JoinDate);
            else
                query = query.OrderByDescending(e => e.JoinDate);
        }
        else
        {
            if (sortDir == "asc")
                query = query.OrderBy(e => e.LastName).ThenBy(e => e.FirstName);
            else
                query = query.OrderByDescending(e => e.LastName).ThenByDescending(e => e.FirstName);
        }

        var data = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var employeeDtos = new List<EmployeeDto>();
        foreach (var emp in data)
        {
            employeeDtos.Add(new EmployeeDto
            {
                Id = emp.Id,
                FirstName = emp.FirstName,
                LastName = emp.LastName,
                Email = emp.Email,
                Phone = emp.Phone,
                Department = emp.Department,
                Designation = emp.Designation,
                Salary = emp.Salary,
                JoinDate = emp.JoinDate,
                Status = emp.Status
            });
        }

        return new PagedResultDto<EmployeeDto>
        {
            Data = employeeDtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
            HasNextPage = page < (int)Math.Ceiling((double)totalCount / pageSize),
            HasPrevPage = page > 1
        };
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var employees = await _context.Employees.ToListAsync();
        
        var total = employees.Count;
        var active = 0;
        var inactive = 0;
        
        foreach (var emp in employees)
        {
            if (emp.Status == "Active")
                active++;
            else
                inactive++;
        }
        
        var deptDict = new Dictionary<string, int>();
        foreach (var emp in employees)
        {
            if (deptDict.ContainsKey(emp.Department))
                deptDict[emp.Department]++;
            else
                deptDict[emp.Department] = 1;
        }
        
        var departments = new List<DepartmentBreakdownDto>();
        foreach (var dept in deptDict)
        {
            departments.Add(new DepartmentBreakdownDto
            {
                Department = dept.Key,
                Count = dept.Value,
                Percentage = total > 0 ? (dept.Value * 100 / total) : 0
            });
        }

        var recentEmployees = new List<EmployeeDto>();
        var sortedEmployees = employees.OrderByDescending(e => e.Id).Take(5);
        foreach (var emp in sortedEmployees)
        {
            recentEmployees.Add(new EmployeeDto
            {
                Id = emp.Id,
                FirstName = emp.FirstName,
                LastName = emp.LastName,
                Email = emp.Email,
                Phone = emp.Phone,
                Department = emp.Department,
                Designation = emp.Designation,
                Salary = emp.Salary,
                JoinDate = emp.JoinDate,
                Status = emp.Status
            });
        }

        return new DashboardDto
        {
            TotalEmployees = total,
            ActiveEmployees = active,
            InactiveEmployees = inactive,
            TotalDepartments = departments.Count,
            DepartmentBreakdown = departments,
            RecentEmployees = recentEmployees
        };
    }

    public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto)
    {
        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Department = dto.Department,
            Designation = dto.Designation,
            Salary = dto.Salary,
            JoinDate = dto.JoinDate,
            Status = dto.Status,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        
        return new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            Department = employee.Department,
            Designation = employee.Designation,
            Salary = employee.Salary,
            JoinDate = employee.JoinDate,
            Status = employee.Status
        };
    }

    public async Task<EmployeeDto?> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        var existing = await _context.Employees.FindAsync(id);
        if (existing == null) return null;

        existing.FirstName = dto.FirstName;
        existing.LastName = dto.LastName;
        existing.Email = dto.Email;
        existing.Phone = dto.Phone;
        existing.Department = dto.Department;
        existing.Designation = dto.Designation;
        existing.Salary = dto.Salary;
        existing.JoinDate = dto.JoinDate;
        existing.Status = dto.Status;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        
        return new EmployeeDto
        {
            Id = existing.Id,
            FirstName = existing.FirstName,
            LastName = existing.LastName,
            Email = existing.Email,
            Phone = existing.Phone,
            Department = existing.Department,
            Designation = existing.Designation,
            Salary = existing.Salary,
            JoinDate = existing.JoinDate,
            Status = existing.Status
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return false;

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
    {
        if (excludeId.HasValue)
        {
            return await _context.Employees.AnyAsync(e => e.Email == email && e.Id != excludeId.Value);
        }
        return await _context.Employees.AnyAsync(e => e.Email == email);
    }
}