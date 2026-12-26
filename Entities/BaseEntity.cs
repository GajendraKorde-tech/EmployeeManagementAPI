
namespace EmployeeAPI.Entities;

public abstract class BaseEntity
{
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime? UpdatedDate { get; set; }= DateTime.UtcNow;

    public string? UpdatedBy { get; set; }
}
