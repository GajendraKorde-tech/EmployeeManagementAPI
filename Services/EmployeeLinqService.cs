using EmployeeAPI.Data;
using EmployeeAPI.DTOs;
using EmployeeAPI.Entities;
using Microsoft.EntityFrameworkCore;
namespace EmployeeAPI.Services;

public class EmployeeLinqService : IEmployeeLinqService
{
    private readonly ApplicationDBContext _context;
    public EmployeeLinqService(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<List<EmployeeLinq>> GetAllEmployeeAsync()
    {
        var employees= await _context.EmployeeLinqs
            //.Where(e => e.IsActive) 
            .ToListAsync();

            return employees;
    }
   public async Task<EmployeeLinq?>GetByIdAsync(int empId)
    {
        var employees = await _context.EmployeeLinqs
            .FirstOrDefaultAsync(e => e.EmpId == empId && e.IsActive);
        return employees;
    }

    public async Task<EmployeeLinq?>CreateEmployeeAsync(CreateEmployeeDto employeeDto)
    {
        var exists = await _context.EmployeeLinqs
            .AnyAsync(e => e.EmailID == employeeDto.EmailID);
        
        if(exists)
        {
            return null;
        }

        var employee = new EmployeeLinq
        {
            Name = employeeDto.Name,
            Address = employeeDto.Address,
            Designation = employeeDto.Designation,
            Salary = employeeDto.Salary,
            EmailID = employeeDto.EmailID,
            IsActive=true
        };

        await _context.EmployeeLinqs.AddAsync(employee);
        await _context.SaveChangesAsync();

        return employee;
    }
    public async Task<int> BulkInsert(List<CreateEmployeeDto> employees)
    {
        var employeeList = employees.Select(x => new EmployeeLinq
        {
            Name = x.Name,
            Address = x.Address,
            Designation = x.Designation,
            Salary = x.Salary,
            EmailID = x.EmailID,
            IsActive = true
        }).ToList();

        await _context.EmployeeLinqs.AddRangeAsync(employeeList);

        await _context.SaveChangesAsync();

        return employeeList.Count;
    }

    public async Task<EmployeeLinq?> UpdateEmployeeAsync(int empId,UpdateEmployeeDto employeeDto)
    {
        var employee = await _context.EmployeeLinqs.FirstOrDefaultAsync(e => e.EmpId == empId && e.IsActive);

        if(employee == null)
        {
            return null;
        }
       employee.Name= employeeDto.Name;
       employee.Address= employeeDto.Address;
       employee.Designation= employeeDto.Designation;
       employee.Salary= employeeDto.Salary;
       employee.EmailID = employeeDto.EmailID;

        await _context.SaveChangesAsync();
        return employee;
    }
    public async Task<bool> DeleteEmployeeAsync(int empId)
    {
        var employee= await _context.EmployeeLinqs.FirstOrDefaultAsync(e=>e .EmpId == empId && e.IsActive);

        if(employee == null)
        {
            return false;
        }
        employee.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}