using EmployeeAPI.Entities;

namespace EmployeeAPI.Repositories;

public interface IEmployeeLinqRepository
{
    Task<List<EmployeeLinq>> GetAllAsync();
    Task<EmployeeLinq?> GetByIdAsync(int empId);
    Task<bool> EmailExistsAsync(string email, int? excludeEmpId = null);
    Task<EmployeeLinq> AddAsync(EmployeeLinq employee);
    Task<int> AddRangeAsync(List<EmployeeLinq> employees);
    Task<EmployeeLinq> UpdateAsync(EmployeeLinq employee);
    Task<bool> SaveChangesAsync();
}
