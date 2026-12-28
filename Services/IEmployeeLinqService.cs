using EmployeeAPI.DTOs;
using EmployeeAPI.Entities;

namespace EmployeeAPI.Services;

public interface IEmployeeLinqService
{
    Task<List<EmployeeLinq>> GetAllEmployeeAsync();
    Task<EmployeeLinq?> GetByIdAsync(int empId);
    Task<EmployeeLinq?> CreateEmployeeAsync(CreateEmployeeDto employeeDto);
    Task<int> BulkInsert(List<CreateEmployeeDto> employees);
    Task<EmployeeLinq?> UpdateEmployeeAsync(int empId, UpdateEmployeeDto employeeDto);
    Task<bool> DeleteEmployeeAsync(int empId);
}
