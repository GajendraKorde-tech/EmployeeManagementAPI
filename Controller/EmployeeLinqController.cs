using EmployeeAPI.DTOs;
using EmployeeAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
namespace EmployeeAPI.Controller;

[Route("api/[controller]")]
[ApiController]
public class EmployeeLinqController : ControllerBase
{
    private readonly IEmployeeLinqService _employeeService;
    public EmployeeLinqController(IEmployeeLinqService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult>GetAllEmployees()
    {
        var employees= await _employeeService.GetAllEmployeeAsync();
        
        if(employees==null)
        {
            return NotFound(new
            {
                message="No Employees Fount"
            });
        }
        return Ok(new
        {
            message = "Employees retrived successfully",
            data = employees
        });
    }

    [HttpGet("EmiId/{empId}")]
    public async Task<IActionResult> GetById(int empId)
    {
        var employee = await _employeeService.GetByIdAsync(empId);

        if (employee == null)
        {
            return NotFound("Employee not Found");
        }
        return Ok(new
        {
            message = "Record Fetched successfully",
            data = employee
        });
    }

    [HttpPost("Single Insert")]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeDto employeeDto)
    {
        var employee = await _employeeService.CreateEmployeeAsync(employeeDto);

        if (employee == null)
        {
            return Conflict(new
            {
                message = "Employee with this email already exists."
            });
        }

        return CreatedAtAction(nameof(GetById), new { empId = employee.EmpId },
            new
            {
                message = "Record Created Successfully",
                data = employee
            });
    }

    [HttpPost("BulkInsert")]
    public async Task<IActionResult> BulkInsert(List<CreateEmployeeDto> employees)
    {
           if (employees == null || !employees.Any())
           {
            return BadRequest("Employee list cannot be empty.");
           }

               var result = await _employeeService.BulkInsert(employees);

               return Ok(new
               {
                   message = "Employees Created Successfully",
                   totalRecords = result
               });
    }

    [HttpPut("empId")]
    public async Task<IActionResult> UpdateEmployee(int empId, [FromBody] UpdateEmployeeDto employeeDto)
    {
        var employee = await _employeeService.UpdateEmployeeAsync(empId, employeeDto);

        if (employee == null)
        {
            return NotFound("Employee not found or Inactive");
        }
        return Ok(new
        {
            message = "Record Updated Successfully",
            data = employee
        });
    }

    [HttpDelete("empId")]
    public async Task<IActionResult>DeleteEmployee(int empId)
    {
        var isDeleted = await _employeeService.DeleteEmployeeAsync(empId);

        if (!isDeleted)
        {
            return NotFound(new
            {
              message="Employee Not found or already deleted"
            });
        }
        return Ok(new
        {
            message = "Employee deleted successfully"
        });
    }
}