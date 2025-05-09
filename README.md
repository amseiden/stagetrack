# Stagetrack - Modular Warehouse Management System

Stagetrack is a modern, modular Warehouse Management System (WMS) built with .NET 8 and following clean architecture principles. It provides a comprehensive solution for managing warehouse operations, inventory tracking, and logistics processes.

## 🏗️ Architecture

The solution follows a modular monolith architecture with the following modules:

- **Stagetrack.Users** - Authentication and user management
- **Stagetrack.Projects** - Project creation and lifecycle tracking
- **Stagetrack.Tasks** - Task creation, assignment, and status updates
- **Stagetrack.Inventory** - Inventory tracking and stock updates
- **Stagetrack.Orders** - Managing inbound and outbound orders
- **Stagetrack.Reporting** - Generating reports and dashboards
- **Stagetrack.SharedKernel** - Shared models, interfaces, and utilities

Each module is designed to be independent and follows clean architecture principles with separate layers for:
- API Controllers
- Application Services
- Domain Models
- Data Access

## 🚀 Getting Started

### Prerequisites

- .NET 8 SDK
- SQLite (for development)
- Visual Studio 2022, VS Code, or JetBrains Rider

### Building and Running

1. Clone the repository
```bash
git clone https://github.com/yourusername/stagetrack.git
cd stagetrack
```

2. Build the solution
```bash
dotnet build
```

3. Run the desired module (e.g., Tasks module)
```bash
cd Stagetrack.Tasks
dotnet run
```

### Development Database

The system uses SQLite for development. The connection string can be found in `appsettings.Development.json` of each module.

## 📚 API Documentation

Each module exposes its API documentation via Swagger UI at `/swagger` endpoint when running in development mode.

Common endpoints across modules:
- `POST /{resource}` - Create a new resource
- `GET /{resource}/{id}` - Get resource by ID
- `PUT /{resource}/{id}` - Update resource
- `DELETE /{resource}/{id}` - Delete resource
- `GET /{resource}` - List resources (with pagination)

## 🧪 Testing

The solution includes unit tests using xUnit and Moq. To run the tests:

```bash
dotnet test
```

## 📦 Dependencies

- ASP.NET Core 8
- Entity Framework Core
- AutoMapper
- MediatR
- Swagger/OpenAPI
- xUnit
- Moq

## 🔒 Security

- JWT-based authentication
- Role-based authorization
- Password hashing
- HTTPS enforcement
- CORS policy configuration

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.
