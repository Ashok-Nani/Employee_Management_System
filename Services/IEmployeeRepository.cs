using EMS_API.Models;
using EMS_API.DTOs;

namespace EMS_API.Services
{
    public interface IEmployeeRepository
    {
        // Get employee by ID
        Task<Employee?> GetByIdAsync(int id);
        
        // Get paginated employees with search, filter, sort
        Task<PagedResultDto<Employee>> GetPagedAsync(
            string? search, 
            string? department, 
            string? status,
            string? sortBy, 
            string? sortDir, 
            int page, 
            int pageSize);
        
        // Get dashboard data
        Task<DashboardDto> GetDashboardAsync();
        
        // Add new employee
        Task<Employee> AddAsync(Employee employee);
        
        // Update existing employee
        Task<Employee?> UpdateAsync(int id, Employee employee);
        
        // Delete employee
        Task<bool> DeleteAsync(int id);
        
        // Check if email exists (optional excludeId for update scenario)
        Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    }
}