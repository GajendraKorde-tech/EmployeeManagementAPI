using EmployeeAPI.DTOs;
using EmployeeAPI.Entities;
using EmployeeAPI.Repositories;

namespace EmployeeAPI.Services;

public class EmployeeLinqService : IEmployeeLinqService
{
    private readonly IEmployeeLinqRepository _employeeRepository;

    public EmployeeLinqService(IEmployeeLinqRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<EmployeeLinq>> GetAllEmployeeAsync()
    {
        return await _employeeRepository.GetAllAsync();
    }

    public async Task<EmployeeLinq?> GetByIdAsync(int empId)
    {
        return await _employeeRepository.GetByIdAsync(empId);
    }

    public async Task<EmployeeLinq?> CreateEmployeeAsync(CreateEmployeeDto employeeDto)
    {
        var exists = await _employeeRepository.EmailExistsAsync(employeeDto.EmailID);
        if (exists)
        {
            return null;
        }

        var employee = new EmployeeLinq
        {
            Name = employeeDto.Name ?? string.Empty,
            Address = employeeDto.Address,
            Designation = employeeDto.Designation,
            Salary = employeeDto.Salary,
            EmailID = employeeDto.EmailID,
            IsActive = employeeDto.IsActive,
            CreatedBy = string.IsNullOrWhiteSpace(employeeDto.CreatedBy) ? "System" : employeeDto.CreatedBy
        };

        return await _employeeRepository.AddAsync(employee);
    }

    public async Task<int> BulkInsert(List<CreateEmployeeDto> employees)
    {
        var employeeList = employees.Select(x => new EmployeeLinq
        {
            Name = x.Name ?? string.Empty,
            Address = x.Address,
            Designation = x.Designation,
            Salary = x.Salary,
            EmailID = x.EmailID,
            IsActive = x.IsActive,
            CreatedBy = string.IsNullOrWhiteSpace(x.CreatedBy) ? "System" : x.CreatedBy
        }).ToList();

        return await _employeeRepository.AddRangeAsync(employeeList);
    }

    public async Task<EmployeeLinq?> UpdateEmployeeAsync(int empId, UpdateEmployeeDto employeeDto)
    {
        var employee = await _employeeRepository.GetByIdAsync(empId);
        if (employee == null)
        {
            return null;
        }

        employee.Name = employeeDto.Name;
        employee.Address = employeeDto.Address;
        employee.Designation = employeeDto.Designation;
        employee.Salary = employeeDto.Salary;
        employee.EmailID = employeeDto.EmailID;
        employee.IsActive = employeeDto.IsActive;
        employee.UpdatedBy = string.IsNullOrWhiteSpace(employeeDto.UpdatedBy) ? "System" : employeeDto.UpdatedBy;

        return await _employeeRepository.UpdateAsync(employee);
    }

    public async Task<bool> DeleteEmployeeAsync(int empId)
    {
        var employee = await _employeeRepository.GetByIdAsync(empId);
        if (employee == null)
        {
            return false;
        }

        employee.IsActive = false;
        await _employeeRepository.UpdateAsync(employee);
        return true;
    }
}
