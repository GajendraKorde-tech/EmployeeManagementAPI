using AutoMapper;
using EmployeeAPI.DTOs;
using EmployeeAPI.Entities;
using EmployeeAPI.Repositories;

namespace EmployeeAPI.Services;

public class EmployeeLinqService : IEmployeeLinqService
{
    private readonly IEmployeeLinqRepository _employeeRepository;
    private readonly IMapper _mapper;

    public EmployeeLinqService(IEmployeeLinqRepository employeeRepository, IMapper mapper)
    {
        _employeeRepository = employeeRepository;
        _mapper = mapper;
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

        var employee = _mapper.Map<EmployeeLinq>(employeeDto);

        return await _employeeRepository.AddAsync(employee);
    }

    public async Task<int> BulkInsert(List<CreateEmployeeDto> employees)
    {
        var employeeList = _mapper.Map<List<EmployeeLinq>>(employees);

        return await _employeeRepository.AddRangeAsync(employeeList);
    }

    public async Task<EmployeeLinq?> UpdateEmployeeAsync(int empId, UpdateEmployeeDto employeeDto)
    {
        var employee = await _employeeRepository.GetByIdAsync(empId);
        if (employee == null)
        {
            return null;
        }

        _mapper.Map(employeeDto, employee);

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
