namespace EmployeeAPI.DTOs;

public class UpdateEmployeeDto
{
    public string Name {  get; set; }=string.Empty;
    public string Address {  get; set; }=string.Empty;
    public string Designation{  get; set; }=string.Empty;
    public decimal Salary { get; set; }
    public string EmailID {  get; set; }=string.Empty;
}
