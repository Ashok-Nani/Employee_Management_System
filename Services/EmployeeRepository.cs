using Microsoft.EntityFrameworkCore;
using EMS_API.Data;
using EMS_API.Models;
using EMS_API.DTOs;

namespace EMS_API.Services
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task<PagedResultDto<Employee>> GetPagedAsync(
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

            switch (sortBy)
            {
                case "salary":
                    if (sortDir == "asc")
                        query = query.OrderBy(e => e.Salary);
                    else
                        query = query.OrderByDescending(e => e.Salary);
                    break;
                case "joindate":
                    if (sortDir == "asc")
                        query = query.OrderBy(e => e.JoinDate);
                    else
                        query = query.OrderByDescending(e => e.JoinDate);
                    break;
                default:
                    if (sortDir == "asc")
                        query = query.OrderBy(e => e.LastName).ThenBy(e => e.FirstName);
                    else
                        query = query.OrderByDescending(e => e.LastName).ThenByDescending(e => e.FirstName);
                    break;
            }

            var data = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResultDto<Employee>
            {
                Data = data,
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
            var active = employees.Count(e => e.Status == "Active");
            var inactive = employees.Count(e => e.Status == "Inactive");
            
            var departments = employees
                .GroupBy(e => e.Department)
                .Select(g => new DepartmentBreakdownDto
                {
                    Department = g.Key,
                    Count = g.Count(),
                    Percentage = total > 0 ? (g.Count() * 100 / total) : 0
                })
                .ToList();

            var recentEmployees = employees
                .OrderByDescending(e => e.Id)
                .Take(5)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Phone = e.Phone,
                    Department = e.Department,
                    Designation = e.Designation,
                    Salary = e.Salary,
                    JoinDate = e.JoinDate,
                    Status = e.Status
                })
                .ToList();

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

        public async Task<Employee> AddAsync(Employee employee)
        {
            employee.CreatedAt = DateTime.UtcNow;
            employee.UpdatedAt = DateTime.UtcNow;
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<Employee?> UpdateAsync(int id, Employee employee)
        {
            var existing = await _context.Employees.FindAsync(id);
            if (existing == null) return null;

            existing.FirstName = employee.FirstName;
            existing.LastName = employee.LastName;
            existing.Email = employee.Email;
            existing.Phone = employee.Phone;
            existing.Department = employee.Department;
            existing.Designation = employee.Designation;
            existing.Salary = employee.Salary;
            existing.JoinDate = employee.JoinDate;
            existing.Status = employee.Status;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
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
                return await _context.Employees
                    .AnyAsync(e => e.Email == email && e.Id != excludeId.Value);
            }
            return await _context.Employees.AnyAsync(e => e.Email == email);
        }
    }
}