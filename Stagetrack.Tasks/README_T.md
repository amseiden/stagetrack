# 💻 Stagetrack.Tasks

📋 **Stagetrack.Tasks** is a powerful backend module crafted to streamline project task management within the modular Stagetrack WMS system. It offers robust capabilities for creating, assigning, tracking, and managing task statuses, empowering warehouse teams to efficiently handle their workflows and project operations.

---

## 🧠 Module Purpose

The Tasks module handles individual task management within projects, allowing teams to organize work items, assign responsibilities, and monitor progress seamlessly. It works hand-in-hand with the Projects module to deliver a comprehensive project management experience tailored for warehouse environments.

## 🧩 Functional Overview

### Core Features
- **Task Creation & Management**: Easily create, update, and delete tasks with rich descriptions
- **Status Tracking**: Follow task progress through clear status transitions
- **Assignment Management**: Assign tasks to specific users or employees
- **Project Integration**: Connect tasks to projects for structured workflow control
- **Filtering & Search**: Utilize advanced queries to find tasks quickly
- **Audit Trail**: Maintain records of task creation and updates

### 🕒 Task Status Flow
```
ToDo → InProgress → Completed
```

## 🏗️ Architecture

### Technology Stack
- **.NET 8** with ASP.NET Core Web API for scalable services
- **Entity Framework Core** as the data access layer
- **PostgreSQL** database running on localhost:5433
- **AutoMapper** for seamless object-to-object mapping
- **FluentValidation** to enforce input validation rules
- **Swagger/OpenAPI** for interactive API documentation and testing

### Module Structure
```
Stagetrack.Tasks/
├── Controllers/          # API endpoints
├── Data/                 # DbContext and Repository
├── Mapping/              # AutoMapper profiles
├── Validators/           # FluentValidation rules
└── Program.cs            # Application configuration
```

### Domain Model: `Task`
Each task includes:
- **Identification**: `Id`, `Title`, `Description`
- **Project Association**: `ProjectId` (links to Projects module)
- **Assignment**: `AssignedTo` (user/employee ID)
- **Status Management**: `Status` (ToDo, InProgress, Completed)
- **Timestamps**: `CreatedAt`, `UpdatedAt`

## 🔗 Integration

### Module Relationships
- **Projects Module**: Tasks are linked to projects via `ProjectId`
- **Users Module**: Task assignment references user IDs
- **Shared Kernel**: Utilizes shared models and interfaces
- **Cross-Module**: Operates independently or as part of the full WMS suite

### API Integration
- RESTful endpoints for full CRUD operations
- JSON-formatted request and response payloads
- Standard HTTP status codes with detailed error handling

## 🗃️ Database

### PostgreSQL Configuration
- **Database**: `stagetrack_tasks`
- **Connection**: `localhost:5433`
- **Schema**: Managed via Entity Framework migrations

### Key Tables
- **Tasks**: Core task entity storing all relevant data
- **Indexes**: Optimized for queries on `ProjectId`, `AssignedTo`, `Status`, and `CreatedAt`

### Database Schema
```sql
Tasks Table:
- **Id** (Guid, PK)
- **Title** (string, required, max 200 chars)
- **Description** (string, max 1000 chars)
- **ProjectId** (Guid, required, FK to Projects)
- **AssignedTo** (Guid, required, FK to Users)
- **Status** (TaskStatus enum)
- **CreatedAt** (DateTime, required)
- **UpdatedAt** (DateTime, nullable)
```

## 🚀 Example Usage

### API Endpoints

#### Create Task
```http
POST /api/tasks
Content-Type: application/json

{
  "title": "Implement Inventory API",
  "description": "Create the initial inventory management API endpoints",
  "projectId": "00000000-0000-0000-0000-000000000001",
  "assignedTo": "00000000-0000-0000-0000-000000000001"
}
```

#### Get Tasks by Project
```http
GET /api/tasks?projectId=00000000-0000-0000-0000-000000000001
```

#### Update Task Status
```http
PUT /api/tasks/{id}
Content-Type: application/json

{
  "title": "Implement Inventory API",
  "description": "Create the initial inventory management API endpoints",
  "status": "InProgress"
}
```

### Sample Response
```json
{
  "success": true,
  "data": {
    "id": "12345678-1234-1234-1234-123456789012",
    "title": "Implement Inventory API",
    "description": "Create the initial inventory management API endpoints",
    "projectId": "00000000-0000-0000-0000-000000000001",
    "assignedTo": "00000000-0000-0000-0000-000000000001",
    "status": "InProgress",
    "createdAt": "2024-01-15T10:00:00Z",
    "updatedAt": "2024-01-15T14:30:00Z"
  }
}
```

### Seeded Data Examples
The module includes sample tasks for demonstration and testing:
- **Database Design**: Completed task with full lifecycle
- **User Authentication**: Completed task with timestamps
- **API Documentation**: In-progress task
- **Project API Implementation**: ToDo task
- **Task Management**: ToDo task

## 🧾 Swagger / Port Info

### API Documentation
- **Swagger UI**: http://localhost:5179/swagger
- **Port**: 5179
- **Auto-launch**: Swagger UI opens automatically in development mode

### Available Endpoints
- `POST /api/tasks` - Create new task
- `GET /api/tasks` - List tasks with filtering
- `GET /api/tasks/{id}` - Get task by ID
- `PUT /api/tasks/{id}` - Update task
- `DELETE /api/tasks/{id}` - Delete task

### Query Parameters
- `projectId` - Filter by project
- `assignedTo` - Filter by assigned user
- `status` - Filter by task status (ToDo, InProgress, Completed)

## 🔧 Setup & Configuration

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
  -e POSTGRES_DB=stagetrack_tasks \
  -p 5433:5432 \
  -d postgres:16
```

### Connection String
```json
{
  "ConnectionStrings": {
    "TasksConnection": "Host=localhost;Port=5433;Database=stagetrack_tasks;Username=stagetrack;Password=stagetrack"
  }
}
```

### Running the Module
```bash
cd Stagetrack.Tasks
dotnet run
```

The module will:
- Automatically create the database if it does not exist
- Seed sample data on first run
- Open Swagger UI automatically in development mode
- Listen on http://localhost:5179

## 🔐 Validation Rules

- **Title**: Required, max 200 characters
- **Description**: Optional, max 1000 characters
- **ProjectId**: Required, must be a valid GUID
- **AssignedTo**: Required, must be a valid GUID
- **Status**: Must be a valid enum value (ToDo, InProgress, Completed)

## 🔐 Security & Performance

- **Input Validation**: Comprehensive FluentValidation rules ensure data integrity
- **Database Indexes**: Optimized for common query patterns to enhance performance
- **Error Handling**: Provides meaningful error messages with proper HTTP status codes
- **Soft Delete**: Supports marking tasks as inactive instead of permanent deletion
- **Audit Trail**: Complete tracking of creation and modification timestamps