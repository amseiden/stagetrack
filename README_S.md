# Stagetrack - Modular Warehouse Management System

Stagetrack is a modern, modular Warehouse Management System (WMS) built with .NET 8 and clean architecture principles. It enables efficient digitalization of warehouse operations including project planning, task execution, inventory control, order fulfillment, and analytics.

## 🏗️ Architecture Overview

Stagetrack is structured as a modular web application. Each module is self-contained and follows clean architecture principles with separate layers for API Controllers, Application Services, Domain Models, and Data Access. Communication between modules is currently implicit through shared models (SharedKernel).

### ✅ Modules

#### **Stagetrack.Users** - Authentication and User Management
- JWT-based authentication and role-based authorization
- Roles: Admin, Company, Employee, Vendor, Customer
- Secure registration and login (BCrypt)
- Unique email/username constraints
- Token-protected user profile endpoint
- Swagger: `http://localhost:5178/swagger`

#### **Stagetrack.Projects** - Project Lifecycle Management
- Create and manage logistics-related projects
- Supports project types and statuses
- Tracks metadata such as customer, start date, and deadlines
- AutoMapper and FluentValidation integration
- Swagger: `http://localhost:5180/swagger`

#### **Stagetrack.Tasks** - Task Management
- Create, assign, and track task progress
- Tasks can be linked to projects and users
- Status tracking (Pending, In Progress, Done)
- Priority and deadline handling
- Swagger: `http://localhost:5179/swagger`

#### **Stagetrack.Inventory** - Inventory Item Tracking
- Add and manage inventory items with detailed attributes:
  - Dimensions (mm), weight (kg), temperature constraints
  - SKU, barcode, batch/serial numbers, RFID tag
  - Handling instructions and palletization data
- Filtering and pagination by SKU, name, company, etc.
- Soft delete implementation
- Swagger: `http://localhost:5181/swagger`

#### **Stagetrack.Orders** - Inbound and Outbound Order Processing
- Manage orders containing multiple line items
- Support for different order types (inbound, outbound)
- Track order status and timestamps
- Integrates with Inventory module for item references
- Swagger: `http://localhost:5182/swagger`

#### **Stagetrack.Reporting** - Analytics and Dashboards
- Generate reports such as stock overview and task summary
- Queries span across Inventory, Projects, and Tasks
- Mapping and aggregation via AutoMapper
- Expandable for future dashboard visualizations
- Swagger: `http://localhost:5183/swagger`

#### **Stagetrack.SharedKernel**
- Shared utility classes, enums, constants, and interfaces
- Common `BaseEntity`, `AuditableEntity`, enums (e.g., TaskStatus)
- Keeps modules decoupled and consistent

---

## 🚀 Getting Started

### Prerequisites

- .NET 8 SDK
- PostgreSQL (local or Docker)
- JetBrains Rider / Visual Studio / VS Code

### Running Modules

Each module runs independently on a unique port. Example:

```bash
cd Stagetrack.Tasks
dotnet run
```

### 🔍 Swagger UI Auto-Launch

All modules are configured to automatically open Swagger UI 
in the browser upon startup only in development environment. 

✅ LaunchSettings.json
- `"launchBrowser": true` and `"launchUrl": "swagger"` set for each module
- Works in IDEs like Rider and Visual Studio

✅ Program.cs Fallback Logic
If launched via `dotnet run` or other CLI tools:
- Automatically opens the Swagger UI in the browser
- Runs only in development environment
- Cross-platform support (Windows, macOS, Linux)
- Uses `Task.Run` to avoid blocking the main thread
- Catches and ignores any launch errors
- Waits 2 seconds before launching for better reliability

> This ensures a smooth developer experience regardless of how you start each module.

Access Swagger UI at:
- `http://localhost:5178/swagger` (Users)
- `http://localhost:5179/swagger` (Tasks)
- `http://localhost:5180/swagger` (Projects)
- `http://localhost:5181/swagger` (Inventory)
- `http://localhost:5182/swagger` (Orders)
- `http://localhost:5183/swagger` (Reporting)

> Each module opens its Swagger UI automatically at launch.

## 🧪 Testing

Run unit tests:
```bash
dotnet test
```

## 🛡️ Security

- JWT Bearer tokens
- Secure password hashing with BCrypt
- Role-based endpoint protection
- FluentValidation for all inputs
- CORS configured per environment

## 📚 Technologies

- ASP.NET Core 8
- PostgreSQL via EF Core
- FluentValidation
- AutoMapper
- Swagger/OpenAPI
- xUnit / Moq

## 📄 License

MIT License. See LICENSE file.
