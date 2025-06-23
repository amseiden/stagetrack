# 🚧 Stagetrack.Projects - Project Management Module

 **Stagetrack.Projects** is a backend module designed for project management within the modular Stagetrack WMS system. It provides comprehensive project creation, tracking, and lifecycle management capabilities to organize warehouse operations and initiatives.

---

## ✅ Module Purpose

_This module empowers structured warehouse project execution and oversight._ 📁

The Projects module is responsible for managing warehouse projects and initiatives, enabling teams to organize work into structured projects with defined timelines, priorities, and status tracking. It serves as the foundation for task management and provides a hierarchical structure for warehouse operations.

## ✅ Functional Overview

### Core Features
- 📌 **Project Creation & Management**: Create, update, and delete projects with detailed descriptions
- 📈 **Status Tracking**: Monitor project progress through defined status transitions
- 🚦 **Priority Management**: Set and track project priorities (Low, Medium, High, Critical)
- ⏳ **Timeline Management**: Track project start and end dates
- 🏢 **Company Isolation**: Multi-tenant support with company-based project organization
- 🔍 **Filtering & Search**: Advanced query capabilities for project discovery
- 🕒 **Audit Trail**: Track project creation and modification timestamps

### Project Status Flow
```
Planning → Active → OnHold → Completed → Cancelled
```

### Priority Levels
- **Low**: Minor improvements and maintenance tasks
- **Medium**: Standard operational projects
- **High**: Important initiatives with business impact
- **Critical**: Urgent projects requiring immediate attention

## 🧠 Architecture

### Technology Stack
- **.NET 8** with ASP.NET Core Web API
- **Entity Framework Core** for data access
- **PostgreSQL** database (localhost:5433)
- **AutoMapper** for object mapping
- **FluentValidation** for input validation
- **Swagger/OpenAPI** for API documentation

### Module Structure
```
Stagetrack.Projects/
├── Controllers/          # API endpoints
├── Data/                # DbContext and Repository
├── Mapping/             # AutoMapper profiles
├── Validators/          # FluentValidation rules
└── Program.cs           # Application configuration
```

### Domain Model: `Project`
Each project includes:
- **Identification**: `Id`, `Name`, `Description`
- **Timeline**: `StartDate`, `EndDate`
- **Status Management**: `Status` (Planning, Active, OnHold, Completed, Cancelled)
- **Priority**: `Priority` (Low, Medium, High, Critical)
- **Ownership**: `CompanyId` for multi-tenant support
- **Timestamps**: `CreatedAt`, `UpdatedAt`

---

## 🔗 Integration & Dependencies

### Module Relationships
- **Tasks Module**: Projects serve as containers for tasks via `ProjectId`
- **Users Module**: Project assignment and ownership tracking
- **Shared Kernel**: Uses shared models and interfaces
- **Cross-Module**: Can be used independently or as part of the complete WMS

### API Integration
- RESTful API endpoints for CRUD operations
- JSON-based request/response format
- Standard HTTP status codes and error handling

---

## 🗄️ Database

### PostgreSQL Configuration
- **Database**: `stagetrack_projects`
- **Connection**: `localhost:5433`
- **Schema**: Automatic creation with Entity Framework migrations

### Key Tables
- **Projects**: Main project entity with all project-related data
- **Indexes**: Optimized for `CompanyId`, `Status`, `Priority`, and `CreatedAt` queries

### Database Schema
```sql
Projects Table:
- Id (Guid, PK)
- Name (string, required, max 200 chars)
- Description (string, max 1000 chars)
- StartDate (DateTime, required)
- EndDate (DateTime, nullable)
- Status (ProjectStatus enum)
- Priority (ProjectPriority enum)
- CompanyId (Guid, required)
- CreatedAt (DateTime, required)
- UpdatedAt (DateTime, nullable)
```

---

## 🚀 Example Usage

### API Endpoints

#### Create Project
```http
POST /api/projects
Content-Type: application/json

{
  "name": "Warehouse Automation Implementation",
  "description": "Implement automated picking and sorting systems",
  "startDate": "2024-01-15T00:00:00Z",
  "endDate": "2024-06-30T00:00:00Z",
  "status": "Planning",
  "priority": "High",
  "companyId": "00000000-0000-0000-0000-000000000001"
}
```

#### Get Projects by Company
```http
GET /api/projects?companyId=00000000-0000-0000-0000-000000000001
```

#### Update Project Status
```http
PUT /api/projects/{id}
Content-Type: application/json

{
  "name": "Warehouse Automation Implementation",
  "description": "Implement automated picking and sorting systems",
  "status": "Active",
  "priority": "High"
}
```

### Sample Response
```json
{
  "success": true,
  "data": {
    "id": "12345678-1234-1234-1234-123456789012",
    "name": "Warehouse Automation Implementation",
    "description": "Implement automated picking and sorting systems",
    "startDate": "2024-01-15T00:00:00Z",
    "endDate": "2024-06-30T00:00:00Z",
    "status": "Active",
    "priority": "High",
    "companyId": "00000000-0000-0000-0000-000000000001",
    "createdAt": "2024-01-15T10:00:00Z",
    "updatedAt": "2024-01-15T14:30:00Z"
  }
}
```

### Seeded Data Examples
The module includes sample projects for testing:
- **Database Design**: Completed project with full lifecycle
- **User Authentication**: Completed project with timestamps
- **API Documentation**: Active project
- **Project API Implementation**: Planning project
- **Task Management**: Active project

---

## 🌐 Swagger & Port Info

### API Documentation
- **Swagger UI**: http://localhost:5180/swagger
- **Port**: 5180
- **Auto-launch**: Swagger UI opens automatically in development mode

### Available Endpoints
- `POST /api/projects` - Create new project
- `GET /api/projects` - List projects with filtering
- `GET /api/projects/{id}` - Get project by ID
- `PUT /api/projects/{id}` - Update project
- `DELETE /api/projects/{id}` - Delete project

### Query Parameters
- `companyId` - Filter by company
- `status` - Filter by project status
- `priority` - Filter by project priority
- `dateFrom` - Filter by start date
- `dateTo` - Filter by end date

---

## ⚙️ Setup & Configuration

### Prerequisites
- .NET 8 SDK
- PostgreSQL running on `localhost:5433`
- Docker (recommended for database)

### Database Setup
```bash
# Using Docker
docker run --name stagetrack-postgres \
  -e POSTGRES_USER=stagetrack \
  -e POSTGRES_PASSWORD=stagetrack \
  -e POSTGRES_DB=stagetrack_projects \
  -p 5433:5432 \
  -d postgres:16
```

### Connection String
```json
{
  "ConnectionStrings": {
    "ProjectsConnection": "Host=localhost;Port=5433;Database=stagetrack_projects;Username=stagetrack;Password=stagetrack"
  }
}
```

### Running the Module
```bash
cd Stagetrack.Projects
dotnet run
```

The module will:
- Auto-create the database if it doesn't exist
- Seed sample data on first run
- Open Swagger UI automatically in development mode
- Start listening on http://localhost:5180

---

## ✅ Validation Rules

- **Name**: Required, max 200 characters
- **Description**: Optional, max 1000 characters
- **StartDate**: Required, must be valid date
- **EndDate**: Optional, must be after StartDate if provided
- **Status**: Must be valid enum value (Planning, Active, OnHold, Completed, Cancelled)
- **Priority**: Must be valid enum value (Low, Medium, High, Critical)
- **CompanyId**: Required, must be valid GUID

---

## 🔐 Security & Performance

- **Input Validation**: Comprehensive FluentValidation rules
- **Database Indexes**: Optimized for common query patterns
- **Error Handling**: Meaningful error messages and proper HTTP status codes
- **Soft Delete**: Projects can be marked as inactive rather than deleted
- **Audit Trail**: Complete creation and modification tracking
- **Multi-tenant**: Company-based data isolation

---

## 📋 Project Management Features

### Status Transitions
- **Planning**: Initial project setup and planning phase
- **Active**: Project is currently being executed
- **OnHold**: Project temporarily paused
- **Completed**: Project successfully finished
- **Cancelled**: Project terminated

### Priority Management
- **Low**: Minor improvements, maintenance tasks
- **Medium**: Standard operational projects
- **High**: Important initiatives with business impact
- **Critical**: Urgent projects requiring immediate attention

### Timeline Tracking
- **StartDate**: When the project begins
- **EndDate**: Expected completion date
- **Duration**: Calculated based on start and end dates
- **Progress**: Tracked through status changes 