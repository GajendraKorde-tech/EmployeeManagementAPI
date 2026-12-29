using AutoMapper;
using EmployeeAPI.DTOs;
using EmployeeAPI.Entities;
using EmployeeAPI.Mappings;
using EmployeeAPI.Repositories;
using EmployeeAPI.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EmployeeAPI.Tests;

public class EmployeeLinqServiceTests
{
    private readonly Mock<IEmployeeLinqRepository> _mockRepository;
    private readonly IMapper _mapper;
    private readonly EmployeeLinqService _service;

    public EmployeeLinqServiceTests()
    {
        _mockRepository = new Mock<IEmployeeLinqRepository>();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<EmployeeProfile>(), NullLoggerFactory.Instance);
        config.AssertConfigurationIsValid();
        _mapper = config.CreateMapper();
        _service = new EmployeeLinqService(_mockRepository.Object, _mapper);
    }

    [Fact]
    public async Task CreateEmployeeAsync_MapsAndCreatesEmployee_WhenEmailDoesNotExist()
    {
        var dto = new CreateEmployeeDto
        {
            Name = null,
            Address = "123 Main St",
            Designation = "Developer",
            Salary = 80000m,
            EmailID = "dev@example.com",
            IsActive = true,
            CreatedBy = "   "
        };

        _mockRepository.Setup(r => r.EmailExistsAsync(dto.EmailID)).ReturnsAsync(false);
        _mockRepository.Setup(r => r.AddAsync(It.IsAny<EmployeeLinq>()))
            .ReturnsAsync((EmployeeLinq e) => e);

        var result = await _service.CreateEmployeeAsync(dto);

        Assert.NotNull(result);
        Assert.Equal(string.Empty, result.Name);
        Assert.Equal("1", result.CreatedBy);
        Assert.Equal(dto.Address, result.Address);
        Assert.Equal(dto.Designation, result.Designation);
        Assert.Equal(dto.Salary, result.Salary);
        Assert.Equal(dto.EmailID, result.EmailID);
        Assert.True(result.IsActive);
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<EmployeeLinq>()), Times.Once);
    }

    [Fact]
    public async Task CreateEmployeeAsync_ReturnsNull_WhenEmailExists()
    {
        var dto = new CreateEmployeeDto { EmailID = "existing@example.com" };
        _mockRepository.Setup(r => r.EmailExistsAsync(dto.EmailID)).ReturnsAsync(true);

        var result = await _service.CreateEmployeeAsync(dto);

        Assert.Null(result);
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<EmployeeLinq>()), Times.Never);
    }

    [Fact]
    public async Task BulkInsert_MapsAllEmployeesAndCallsAddRangeAsync()
    {
        var dtos = new List<CreateEmployeeDto>
        {
            new()
            {
                Name = "Alice",
                Address = "123 Main St",
                Designation = "Engineer",
                Salary = 90000m,
                EmailID = "alice@example.com",
                IsActive = true,
                CreatedBy = "admin"
            },
            new()
            {
                Name = null,
                Address = "456 Oak Ave",
                Designation = "QA",
                Salary = 70000m,
                EmailID = "bob@example.com",
                IsActive = false,
                CreatedBy = ""
            }
        };

        List<EmployeeLinq>? capturedEmployees = null;
        _mockRepository.Setup(r => r.AddRangeAsync(It.IsAny<List<EmployeeLinq>>()))
            .Callback<List<EmployeeLinq>>(list => capturedEmployees = list)
            .ReturnsAsync(2);

        var count = await _service.BulkInsert(dtos);

        Assert.Equal(2, count);
        Assert.NotNull(capturedEmployees);
        Assert.Equal(2, capturedEmployees.Count);

        Assert.Equal("Alice", capturedEmployees[0].Name);
        Assert.Equal("admin", capturedEmployees[0].CreatedBy);
        Assert.True(capturedEmployees[0].IsActive);

        Assert.Equal(string.Empty, capturedEmployees[1].Name);
        Assert.Equal("1", capturedEmployees[1].CreatedBy);
        Assert.False(capturedEmployees[1].IsActive);
    }

    [Fact]
    public async Task UpdateEmployeeAsync_MapsOntoExistingEmployee_WhenFound()
    {
        var existing = new EmployeeLinq
        {
            EmpId = 42,
            Name = "Old Name",
            Address = "Old Address",
            Designation = "Junior",
            Salary = 50000m,
            EmailID = "old@example.com",
            IsActive = true,
            CreatedBy = "creator"
        };
        var dto = new UpdateEmployeeDto
        {
            Name = "New Name",
            Address = "New Address",
            Designation = "Senior",
            Salary = 95000m,
            EmailID = "new@example.com",
            IsActive = false,
            UpdatedBy = "  "
        };

        _mockRepository.Setup(r => r.GetByIdAsync(42)).ReturnsAsync(existing);
        _mockRepository.Setup(r => r.UpdateAsync(existing)).ReturnsAsync(existing);

        var result = await _service.UpdateEmployeeAsync(42, dto);

        Assert.NotNull(result);
        Assert.Equal(42, result.EmpId);
        Assert.Equal("creator", result.CreatedBy);
        Assert.Equal("New Name", result.Name);
        Assert.Equal("New Address", result.Address);
        Assert.Equal("Senior", result.Designation);
        Assert.Equal(95000m, result.Salary);
        Assert.Equal("new@example.com", result.EmailID);
        Assert.False(result.IsActive);
        Assert.Equal("1", result.UpdatedBy);
        _mockRepository.Verify(r => r.UpdateAsync(existing), Times.Once);
    }

    [Fact]
    public async Task UpdateEmployeeAsync_ReturnsNull_WhenEmployeeNotFound()
    {
        _mockRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((EmployeeLinq?)null);

        var result = await _service.UpdateEmployeeAsync(99, new UpdateEmployeeDto());

        Assert.Null(result);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<EmployeeLinq>()), Times.Never);
    }
}

