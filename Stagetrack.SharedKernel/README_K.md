# Stagetrack.SharedKernel

🔧 **Stagetrack.SharedKernel** is the foundational shared library that provides common domain models, DTOs, interfaces, and utilities used across all Stagetrack WMS modules. It ensures consistency, reduces code duplication, and establishes the core domain language for the entire system.

---

## ✅ Module Purpose

The SharedKernel module serves as the central repository for shared domain models, data transfer objects (DTOs), interfaces, enums, and common utilities that are used across multiple Stagetrack modules. It establishes the core domain language and ensures consistency throughout the WMS system.

## ✅ Functional Overview

### Core Responsibilities
- **Domain Models**: Centralized entity definitions used across modules
- **DTOs**: Data transfer objects for API communication
- **Interfaces**: Common contracts for repositories and services
- **Enums**: Shared enumeration types for status, roles, and categories
- **Exceptions**: Custom exception types for error handling
- **Configuration**: Shared configuration classes and settings
- **Utilities**: Common helper classes and extensions

### Key Components
- **Models**: Core domain entities (User, Project, Task, InventoryItem, Order, etc.)
- **DTOs**: Request/response objects for API endpoints
- **Interfaces**: Repository and service contracts
- **Enums**: Status, priority, and type enumerations
- **Exceptions**: Custom exception hierarchy
- **Configuration**: Module settings and options

## ✅ Architecture

### Technology Stack
- **.NET 8** Class Library
- **Entity Framework Core** annotations and configurations
- **AutoMapper** profile support
- **FluentValidation** attribute support
- **JSON.NET** serialization attributes

### Module Structure
```
Stagetrack.SharedKernel/
├── Models/              # Domain entities
├── DTOs/               # Data transfer objects
├── Interfaces/         # Repository and service contracts
├── Enums/             # Shared enumerations
├── Exceptions/        # Custom exception types
├── Configuration/     # Shared configuration classes
└── Class1.cs          # Placeholder (can be removed)
```

### Domain Models Overview

#### User Model
```csharp
- Id (Guid, PK)
- Email (string, required, unique)
- FullName (string, required)
- Role (UserRole enum)
- CompanyId (Guid, required)
- CreatedAt (DateTime)
- UpdatedAt (DateTime)
```

#### Project Model
```csharp
- Id (Guid, PK)
- Name (string, required)
- Description (string)
- StartDate (DateTime, required)
- EndDate (DateTime)
- Status (ProjectStatus enum)
- Priority (ProjectPriority enum)
- CompanyId (Guid, required)
- CreatedAt (DateTime)
- UpdatedAt (DateTime)
```

#### Task Model
```csharp
- Id (Guid, PK)
- Title (string, required)
- Description (string)
- ProjectId (Guid, required, FK)
- AssignedTo (Guid, required, FK to User)
- Status (TaskStatus enum)
- CreatedAt (DateTime)
- UpdatedAt (DateTime)
```

#### InventoryItem Model
```csharp
- Id (Guid, PK)
- Name (string, required)
- SKU (string, required, unique)
- Description (string)
- Category (string)
- QuantityOnHand (int)
- UnitPrice (decimal)
- CompanyId (Guid, required)
- IsActive (bool)
- CreatedAt (DateTime)
- UpdatedAt (DateTime)
```

#### Order Model
```csharp
- Id (Guid, PK)
- OrderNumber (string, required, unique)
- Type (OrderType enum)
- Status (OrderStatus enum)
- SourceCompanyId (Guid)
- DestinationCompanyId (Guid)
- ExpectedArrivalDate (DateTime)
- PlannedShipDate (DateTime)
- CreatedAt (DateTime)
- UpdatedAt (DateTime)
- CreatedByUserId (Guid)
- Barcode (string)
- IsCancelled (bool)
```

## ✅ Integration

### Module Dependencies
All Stagetrack modules depend on SharedKernel for:
- **Domain Models**: Consistent entity definitions
- **DTOs**: Standardized API contracts
- **Interfaces**: Common service and repository contracts
- **Enums**: Shared enumeration values
- **Exceptions**: Unified error handling

### Cross-Module Usage
- **Users Module**: Uses User model, UserRole enum, authentication DTOs
- **Projects Module**: Uses Project model, ProjectStatus/Priority enums
- **Tasks Module**: Uses Task model, TaskStatus enum, Project relationship
- **Inventory Module**: Uses InventoryItem model, query parameters
- **Orders Module**: Uses Order model, OrderType/Status enums, line items
- **Reporting Module**: Uses all models for cross-database reporting

### API Integration
- **Consistent DTOs**: Standardized request/response objects
- **Validation**: Shared validation attributes and rules
- **Serialization**: Consistent JSON serialization behavior
- **Error Handling**: Unified exception types and error responses

## ✅ Database

### No Direct Database
The SharedKernel module does not have its own database. Instead, it provides:
- **Entity Models**: Used by individual modules in their DbContexts
- **Annotations**: Entity Framework attributes for database configuration
- **Relationships**: Foreign key definitions and navigation properties
- **Constraints**: Data annotations for validation and constraints

### Shared Database Schema
Each module uses SharedKernel models to define its database schema:
- **Users Module**: Uses User model for Users table
- **Projects Module**: Uses Project model for Projects table
- **Tasks Module**: Uses Task model for Tasks table
- **Inventory Module**: Uses InventoryItem model for InventoryItems table
- **Orders Module**: Uses Order model for Orders table

## ✅ Example Usage

### Domain Model Usage
```csharp
// In any module's DbContext
public class SomeDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<Task> Tasks { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Entity configurations using SharedKernel models
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.HasIndex(e => e.Email).IsUnique();
        });
    }
}
```

### DTO Usage
```csharp
// In any module's controller
[HttpPost]
public async Task<ActionResult<ApiResponse<ProjectDto>>> CreateProject(
    [FromBody] CreateProjectDto createProjectDto)
{
    // SharedKernel DTOs provide consistent API contracts
    var project = _mapper.Map<Project>(createProjectDto);
    var result = await _projectRepository.AddAsync(project);
    var response = _mapper.Map<ProjectDto>(result);
    
    return Ok(new ApiResponse<ProjectDto>
    {
        Success = true,
        Data = response
    });
}
```

### Interface Usage
```csharp
// In any module's service
public class ProjectService : IProjectService
{
    private readonly IRepository<Project> _projectRepository;
    
    public ProjectService(IRepository<Project> projectRepository)
    {
        _projectRepository = projectRepository;
    }
    
    public async Task<IEnumerable<Project>> GetProjectsByCompanyAsync(Guid companyId)
    {
        // Using SharedKernel interfaces for consistent repository pattern
        return await _projectRepository.GetAllAsync(p => p.CompanyId == companyId);
    }
}
```

### Enum Usage
```csharp
// Across all modules
public enum ProjectStatus
{
    Planning,
    Active,
    OnHold,
    Completed,
    Cancelled
}

public enum UserRole
{
    Admin,
    Manager,
    Employee
}
```

## ✅ Swagger / Port Info

### No Direct API
The SharedKernel module does not expose any API endpoints or run on a specific port. It is a class library that:
- **Compiles to DLL**: Referenced by other modules
- **No HTTP Server**: Pure business logic and data structures
- **No Swagger**: No API documentation needed

### Indirect API Impact
SharedKernel influences API behavior across all modules:
- **Consistent DTOs**: Standardized request/response formats
- **Shared Models**: Consistent entity structures
- **Common Enums**: Standardized enumeration values
- **Unified Exceptions**: Consistent error handling

## 🚀 Setup & Configuration

### Prerequisites
- .NET 8 SDK
- No database required (class library only)

### Building the Module
```bash
cd Stagetrack.SharedKernel
dotnet build
```

### Referencing in Other Modules
```xml
<!-- In any module's .csproj file -->
<ItemGroup>
    <ProjectReference Include="..\Stagetrack.SharedKernel\Stagetrack.SharedKernel.csproj" />
</ItemGroup>
```

### NuGet Dependencies
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
<PackageReference Include="AutoMapper" Version="12.0.1" />
<PackageReference Include="FluentValidation" Version="11.8.0" />
```

## 🔧 Validation Rules

### Model Validation
- **Required Fields**: Marked with `[Required]` attribute
- **String Lengths**: Defined with `[MaxLength]` attribute
- **Data Types**: Proper .NET types with EF Core annotations
- **Relationships**: Foreign key constraints and navigation properties

### DTO Validation
- **Input Validation**: FluentValidation rules in consuming modules
- **Type Safety**: Strongly-typed properties
- **Serialization**: JSON.NET attributes for API serialization

## 🔒 Security & Performance

### Security Features
- **No Direct Data Access**: Class library only, no database connections
- **Validation Support**: Attributes and interfaces for input validation
- **Type Safety**: Strongly-typed models prevent injection attacks

### Performance Considerations
- **Lightweight**: Minimal dependencies and overhead
- **Compiled**: Fast execution as compiled library
- **Shared**: Reduces code duplication across modules
- **Caching**: Models support EF Core caching strategies

## 📊 Shared Components

### Enums
- **ProjectStatus**: Planning, Active, OnHold, Completed, Cancelled
- **ProjectPriority**: Low, Medium, High, Critical
- **TaskStatus**: ToDo, InProgress, Completed
- **UserRole**: Admin, Manager, Employee
- **OrderType**: Inbound, Outbound
- **OrderStatus**: Pending, Received, Picked, Packed, Shipped, Cancelled

### Interfaces
- **IEntity**: Base interface for all domain entities
- **IRepository<T>**: Generic repository pattern interface
- **IUnitOfWork**: Unit of work pattern interface

### Exceptions
- **StagetrackException**: Base exception for all Stagetrack modules
- **ValidationException**: For input validation errors
- **NotFoundException**: For entity not found scenarios

### Configuration
- **ModuleSettings**: Base configuration class for module settings
- **ApiResponse<T>**: Standardized API response wrapper
- **PaginatedResult<T>**: Pagination support for collections 