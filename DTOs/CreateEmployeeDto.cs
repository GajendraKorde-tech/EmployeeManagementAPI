namespace EmployeeAPI.DTOs;

public class CreateEmployeeDto
{
    public string? Name { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public decimal Salary {  get; set; }
    public string EmailID { get; set; } = string.Empty;

}
