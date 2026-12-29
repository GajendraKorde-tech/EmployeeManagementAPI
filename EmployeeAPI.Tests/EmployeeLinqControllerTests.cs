using EmployeeAPI.DTOs;
using EmployeeAPI.Entities;
using EmployeeAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace EmployeeAPI.Tests;

public class EmployeeLinqControllerTests
{
    private readonly Mock<IEmployeeLinqService> _mockService;
    private readonly EmployeeLinqController _controller;

    public EmployeeLinqControllerTests()
    {
        _mockService = new Mock<IEmployeeLinqService>();
        _controller = new EmployeeLinqController(_mockService.Object);
    }

    private static T? GetProperty<T>(object? obj, string propertyName)
    {
        Assert.NotNull(obj);
        var prop = obj.GetType().GetProperty(propertyName);
        Assert.NotNull(prop);
        return (T?)prop.GetValue(obj);
    }

    private static EmployeeLinq CreateSampleEmployee(int empId = 1, string name = "Alice", string email = "alice@example.com") =>
        new()
        {
            EmpId = empId,
            Name = name,
            Address = "123 Main St",
            Designation = "Engineer",
            Salary = 75000m,
            EmailID = email,
            IsActive = true,
            CreatedBy = "admin",
            CreatedDate = DateTime.UtcNow
        };

    #region GetAllEmployees

    [Fact]
    public async Task GetAllEmployees_ReturnsOk_WhenEmployeesExist()
    {
        var employees = new List<EmployeeLinq>
        {
            CreateSampleEmployee(1, "Alice", "alice@example.com"),
            CreateSampleEmployee(2, "Bob", "bob@example.com")
        };
        _mockService.Setup(s => s.GetAllEmployeeAsync()).ReturnsAsync(employees);

        var result = await _controller.GetAllEmployees();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Employees retrieved successfully", GetProperty<string>(okResult.Value, "message"));
        var data = GetProperty<List<EmployeeLinq>>(okResult.Value, "data");
        Assert.NotNull(data);
        Assert.Equal(2, data.Count);
    }

    [Fact]
    public async Task GetAllEmployees_ReturnsNotFound_WhenListIsEmpty()
    {
        _mockService.Setup(s => s.GetAllEmployeeAsync()).ReturnsAsync(new List<EmployeeLinq>());

        var result = await _controller.GetAllEmployees();

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("No Employees Found", GetProperty<string>(notFoundResult.Value, "message"));
    }

    [Fact]
    public async Task GetAllEmployees_ReturnsNotFound_WhenServiceReturnsNull()
    {
        _mockService.Setup(s => s.GetAllEmployeeAsync()).ReturnsAsync((List<EmployeeLinq>)null!);

        var result = await _controller.GetAllEmployees();

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("No Employees Found", GetProperty<string>(notFoundResult.Value, "message"));
    }

    #endregion

    #region GetById

    [Fact]
    public async Task GetById_ReturnsOk_WhenEmployeeExists()
    {
        var employee = CreateSampleEmployee(10, "Charlie", "charlie@example.com");
        _mockService.Setup(s => s.GetByIdAsync(10)).ReturnsAsync(employee);

        var result = await _controller.GetById(10);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Record Fetched successfully", GetProperty<string>(okResult.Value, "message"));
        var data = GetProperty<EmployeeLinq>(okResult.Value, "data");
        Assert.NotNull(data);
        Assert.Equal(10, data.EmpId);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenEmployeeDoesNotExist()
    {
        _mockService.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((EmployeeLinq?)null);

        var result = await _controller.GetById(99);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Employee not Found", notFoundResult.Value);
    }

    #endregion

    #region CreateEmployee

    [Fact]
    public async Task CreateEmployee_ReturnsCreatedAtAction_WhenCreatedSuccessfully()
    {
        var dto = new CreateEmployeeDto
        {
            Name = "Dana",
            Address = "456 Oak Ave",
            Designation = "QA",
            Salary = 65000m,
            EmailID = "dana@example.com",
            CreatedBy = "admin"
        };
        var created = CreateSampleEmployee(5, "Dana", "dana@example.com");
        _mockService.Setup(s => s.CreateEmployeeAsync(dto)).ReturnsAsync(created);

        var result = await _controller.CreateEmployee(dto);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(EmployeeLinqController.GetById), createdResult.ActionName);
        Assert.Equal(5, createdResult.RouteValues?["empId"]);
        Assert.Equal("Record Created Successfully", GetProperty<string>(createdResult.Value, "message"));
        var data = GetProperty<EmployeeLinq>(createdResult.Value, "data");
        Assert.NotNull(data);
        Assert.Equal(5, data.EmpId);
    }

    [Fact]
    public async Task CreateEmployee_ReturnsConflict_WhenEmailAlreadyExists()
    {
        var dto = new CreateEmployeeDto
        {
            Name = "Dana",
            EmailID = "duplicate@example.com"
        };
        _mockService.Setup(s => s.CreateEmployeeAsync(dto)).ReturnsAsync((EmployeeLinq?)null);

        var result = await _controller.CreateEmployee(dto);

        var conflictResult = Assert.IsType<ConflictObjectResult>(result);
        Assert.Equal("Employee with this email already exists.", GetProperty<string>(conflictResult.Value, "message"));
    }

    #endregion

    #region BulkInsert

    [Fact]
    public async Task BulkInsert_ReturnsOk_WhenEmployeesProvided()
    {
        var dtos = new List<CreateEmployeeDto>
        {
            new() { Name = "Eve", EmailID = "eve@example.com", CreatedBy = "admin" },
            new() { Name = "Frank", EmailID = "frank@example.com", CreatedBy = "admin" }
        };
        _mockService.Setup(s => s.BulkInsert(dtos)).ReturnsAsync(2);

        var result = await _controller.BulkInsert(dtos);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Employees Created Successfully", GetProperty<string>(okResult.Value, "message"));
        Assert.Equal(2, GetProperty<int>(okResult.Value, "totalRecords"));
        _mockService.Verify(s => s.BulkInsert(dtos), Times.Once);
    }

    [Fact]
    public async Task BulkInsert_ReturnsBadRequest_WhenListIsEmpty()
    {
        var result = await _controller.BulkInsert(new List<CreateEmployeeDto>());

        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Employee list cannot be empty.", badRequestResult.Value);
        _mockService.Verify(s => s.BulkInsert(It.IsAny<List<CreateEmployeeDto>>()), Times.Never);
    }

    [Fact]
    public async Task BulkInsert_ReturnsBadRequest_WhenListIsNull()
    {
        var result = await _controller.BulkInsert(null!);

        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Employee list cannot be empty.", badRequestResult.Value);
        _mockService.Verify(s => s.BulkInsert(It.IsAny<List<CreateEmployeeDto>>()), Times.Never);
    }

    #endregion

    #region UpdateEmployee

    [Fact]
    public async Task UpdateEmployee_ReturnsOk_WhenEmployeeIsUpdated()
    {
        var dto = new UpdateEmployeeDto
        {
            Name = "Alice Updated",
            Address = "789 Pine Rd",
            Designation = "Senior Engineer",
            Salary = 90000m,
            EmailID = "alice@example.com",
            UpdatedBy = "admin"
        };
        var updated = CreateSampleEmployee(1, "Alice Updated", "alice@example.com");
        _mockService.Setup(s => s.UpdateEmployeeAsync(1, dto)).ReturnsAsync(updated);

        var result = await _controller.UpdateEmployee(1, dto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Record Updated Successfully", GetProperty<string>(okResult.Value, "message"));
        var data = GetProperty<EmployeeLinq>(okResult.Value, "data");
        Assert.NotNull(data);
        Assert.Equal("Alice Updated", data.Name);
    }

    [Fact]
    public async Task UpdateEmployee_ReturnsNotFound_WhenEmployeeNotFoundOrInactive()
    {
        var dto = new UpdateEmployeeDto { Name = "Ghost" };
        _mockService.Setup(s => s.UpdateEmployeeAsync(99, dto)).ReturnsAsync((EmployeeLinq?)null);

        var result = await _controller.UpdateEmployee(99, dto);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Employee not found or Inactive", notFoundResult.Value);
    }

    #endregion

    #region DeleteEmployee

    [Fact]
    public async Task DeleteEmployee_ReturnsOk_WhenEmployeeIsDeleted()
    {
        _mockService.Setup(s => s.DeleteEmployeeAsync(1)).ReturnsAsync(true);

        var result = await _controller.DeleteEmployee(1);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Employee deleted successfully", GetProperty<string>(okResult.Value, "message"));
    }

    [Fact]
    public async Task DeleteEmployee_ReturnsNotFound_WhenEmployeeNotFoundOrAlreadyDeleted()
    {
        _mockService.Setup(s => s.DeleteEmployeeAsync(99)).ReturnsAsync(false);

        var result = await _controller.DeleteEmployee(99);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Employee Not found or already deleted", GetProperty<string>(notFoundResult.Value, "message"));
    }

    #endregion
}

