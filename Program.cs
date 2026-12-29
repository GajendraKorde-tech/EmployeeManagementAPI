
using EmployeeAPI.Data;
using EmployeeAPI.Mappings;
using EmployeeAPI.Repositories;
using EmployeeAPI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Read SQL Server connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection is missing in appsettings.json");

// Register EF Core DbContext
builder.Services.AddDbContext<ApplicationDBContext>(options => options.UseSqlServer(connectionString));

// Register repository and service with interfaces
builder.Services.AddScoped<IEmployeeLinqRepository, EmployeeLinqRepository>();
builder.Services.AddScoped<IEmployeeLinqService, EmployeeLinqService>();

// Register AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<EmployeeProfile>());

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();

// Map controller endpoints
app.MapControllers();

app.Run();
