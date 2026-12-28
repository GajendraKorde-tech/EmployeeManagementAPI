namespace EmployeeAPI.DTOs;

public class CreateEmployeeDto : BaseDto
{
    public string CreatedBy { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public string EmailID { get; set; } = string.Empty;
}

public class UpdateEmployeeDto : BaseDto
{
    public string? UpdatedBy { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public string EmailID { get; set; } = string.Empty;
}
