# EmployeeManagementAPI

An **ASP.NET Core Web API** for managing employee records using **Entity Framework Core**, **SQL Server (LocalDB)**, and a clean **Controller → Service → Repository** architecture with **Swagger** documentation.

## Tech Stack

- **.NET 10** (`net10.0`) / **ASP.NET Core Web API**
- **Entity Framework Core** (`Microsoft.EntityFrameworkCore.SqlServer`)
- **AutoMapper** (`AutoMapper`)
- **SQL Server / LocalDB**
- **Swagger / OpenAPI** (`Swashbuckle.AspNetCore`)
- **xUnit & Moq** (Unit Testing)

## Project Structure

```text
EmployeeManagementAPI/
├── Controller/
│   └── EmployeeLinqController.cs      # REST API endpoints
├── Data/
│   └── ApplicationDBContext.cs        # EF Core DbContext & automatic audit tracking
├── DTOs/
│   ├── BaseDto.cs                     # Base DTO with IsActive flag
│   └── CreateEmployeeDto.cs           # CreateEmployeeDto & UpdateEmployeeDto
├── Entities/
│   ├── BaseEntity.cs                  # Audit fields (CreatedDate, CreatedBy, UpdatedDate, UpdatedBy)
│   └── EmployeeLinq.cs                # Employee entity model
├── Mappings/
│   └── EmployeeProfile.cs             # AutoMapper profile (DTOs -> EmployeeLinq)
├── Repositories/
│   ├── IEmployeeLinqRepository.cs     # Repository interface
│   └── EmployeeLinqRepository.cs      # EF Core data access implementation
├── Services/
│   ├── IEmployeeLinqService.cs        # Service interface
│   └── EmployeeLinqService.cs         # Business logic & validation
├── EmployeeAPI.Tests/
│   ├── EmployeeLinqControllerTests.cs # Controller unit tests
│   ├── EmployeeLinqServiceTests.cs    # Service & AutoMapper unit tests
│   └── EmployeeAPI.Tests.csproj
├── Properties/
│   └── launchSettings.json
├── appsettings.json
└── Program.cs
```

## Key Features

- **Layered Architecture:** Separation of concerns across Controller, Service, and Repository layers.
- **AutoMapper Integration:** `EmployeeProfile` maps `CreateEmployeeDto` and `UpdateEmployeeDto` to `EmployeeLinq` and defaults blank `CreatedBy` / `UpdatedBy` values to `"1"`.
- **Automatic Audit Fields:** `ApplicationDBContext` automatically sets `CreatedDate`, `CreatedBy`, `UpdatedDate`, and `UpdatedBy` on `SaveChanges` / `SaveChangesAsync`.
- **Soft Delete:** Deleting an employee sets `IsActive = false` instead of permanently removing the record.
- **Duplicate Email Prevention:** Prevents creating an employee with an existing `EmailID`.
- **Bulk Insert:** Supports inserting multiple employees in a single request.
- **Unit Tests:** Controller and service unit tests in `EmployeeAPI.Tests` using xUnit and Moq.

## API Endpoints

Base route: `/api/EmployeeLinq`

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/EmployeeLinq/GetAll` | Get all employees |
| `GET` | `/api/EmployeeLinq/EmiId/{empId}` | Get an active employee by ID |
| `POST` | `/api/EmployeeLinq/Single Insert` | Create a single employee |
| `POST` | `/api/EmployeeLinq/BulkInsert` | Insert multiple employees |
| `PUT` | `/api/EmployeeLinq/empId?empId={id}` | Update an active employee |
| `DELETE` | `/api/EmployeeLinq/empId?empId={id}` | Soft-delete an active employee |

## Getting Started

### 1. Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQL Server LocalDB (`(localdb)\MyLocalDB`)

### 2. Configure the Database
Update the connection string in `appsettings.json` if needed:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MyLocalDB;Database=EmployeeLinqDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Create the `EmployeeLinqDB` database and `dbo.EmployeeLinqs` table in SQL Server:

```sql
IF DB_ID('EmployeeLinqDB') IS NULL
BEGIN
    CREATE DATABASE EmployeeLinqDB;
END
GO

USE EmployeeLinqDB;
GO

IF OBJECT_ID('dbo.EmployeeLinqs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EmployeeLinqs
    (
        EmpId        INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name         NVARCHAR(MAX)     NOT NULL CONSTRAINT DF_EmployeeLinqs_Name        DEFAULT (''),
        Address      NVARCHAR(MAX)     NOT NULL CONSTRAINT DF_EmployeeLinqs_Address     DEFAULT (''),
        Designation  NVARCHAR(MAX)     NOT NULL CONSTRAINT DF_EmployeeLinqs_Designation DEFAULT (''),
        Salary       DECIMAL(18, 2)    NOT NULL,
        EmailID      NVARCHAR(255)     NOT NULL CONSTRAINT DF_EmployeeLinqs_EmailID     DEFAULT (''),
        IsActive     BIT               NOT NULL CONSTRAINT DF_EmployeeLinqs_IsActive    DEFAULT (1),
        CreatedDate  DATETIME2         NOT NULL CONSTRAINT DF_EmployeeLinqs_CreatedDate DEFAULT (SYSUTCDATETIME()),
        CreatedBy    NVARCHAR(MAX)     NOT NULL CONSTRAINT DF_EmployeeLinqs_CreatedBy   DEFAULT (''),
        UpdatedDate  DATETIME2         NULL,
        UpdatedBy    NVARCHAR(MAX)     NULL
    );
END
GO
```

### 3. Run the API & Open Swagger

```powershell
dotnet run --launch-profile https
```

Then open Swagger UI in your browser:
- **HTTPS:** `https://localhost:7170/swagger`
- **HTTP:** `http://localhost:5102/swagger`

### 4. Run Unit Tests

```powershell
dotnet test
```
