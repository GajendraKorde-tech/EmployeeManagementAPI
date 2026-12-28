using EmployeeAPI.Data;
using EmployeeAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.Repositories;

public class EmployeeLinqRepository : IEmployeeLinqRepository
{
    private readonly ApplicationDBContext _context;

    public EmployeeLinqRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<List<EmployeeLinq>> GetAllAsync()
    {
        return await _context.EmployeeLinqs.ToListAsync();
    }

    public async Task<EmployeeLinq?> GetByIdAsync(int empId)
    {
        return await _context.EmployeeLinqs
            .FirstOrDefaultAsync(e => e.EmpId == empId && e.IsActive);
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeEmpId = null)
    {
        return await _context.EmployeeLinqs.AnyAsync(
            e => e.EmailID == email && (!excludeEmpId.HasValue || e.EmpId != excludeEmpId.Value));
    }

    public async Task<EmployeeLinq> AddAsync(EmployeeLinq employee)
    {
        await _context.EmployeeLinqs.AddAsync(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task<int> AddRangeAsync(List<EmployeeLinq> employees)
    {
        await _context.EmployeeLinqs.AddRangeAsync(employees);
        await _context.SaveChangesAsync();
        return employees.Count;
    }

    public async Task<EmployeeLinq> UpdateAsync(EmployeeLinq employee)
    {
        _context.EmployeeLinqs.Update(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}
