# Stagetrack.Users

## 🔐 User Authentication and Management Module

`Stagetrack.Users` is the authentication and user management module for the modular WMS application **Stagetrack**. It handles secure user registration, login, and account handling for various roles in a logistics ecosystem.

---

## ✅ Features Implemented

### 1. 📦 Domain Models
- `User`: includes `Id`, `Username`, `Email`, `PasswordHash`, `FullName`, `Role`, `CreatedAt`, `UpdatedAt`
- `UserRole` enum: `Admin`, `Company`, `Employee`, `Vendor`, `Customer`

### 2. 📤 Data Transfer Objects (DTOs)
- `RegisterUserDto`: for user registration
- `LoginUserDto`: for authentication
- `UserDto`: for exposing public user data
- `AuthResponseDto`: returns JWT and user info

### 3. 🛢️ Database
- PostgreSQL database configured
- Connection string set for `localhost:5433`
- `stagetrack_users` database created automatically
- Unique constraints on `Username` and `Email`
- Seeded admin user:
    - Username: `admin`
    - Password: `Admin123!`

### 4. 🔐 Authentication & Security
- Password hashing via BCrypt
- JWT-based token generation and validation
- `Authorize` middleware and endpoint protection

### 5. 📡 API Endpoints
| Method | Endpoint             | Description                    | Auth Required |
|--------|----------------------|--------------------------------|----------------|
| POST   | `/api/users/register`| Register a new user            | ❌             |
| POST   | `/api/users/login`   | Authenticate user & return JWT | ❌             |
| GET    | `/api/users/me`      | Get current user info          | ✅             |

### 6. ✅ Validation
- FluentValidation rules for registration and login
- Password must include:
    - Minimum 8 characters
    - At least 1 uppercase, lowercase, digit, and special character
- Duplicate username/email prevention

### 7. 🧱 Architecture
- Clean separation: Controllers, Services, Repositories, DTOs
- AutoMapper for mapping between entities and DTOs
- Dependency Injection throughout
- Swagger UI for easy API testing

---

## 🚀 How to Run

### Prerequisites:
- .NET 8 SDK installed
- PostgreSQL Docker container running on port `5433`:
  ```bash
  docker run --name stagetrack-postgres \
    -e POSTGRES_USER=stagetrack \
    -e POSTGRES_PASSWORD=stagetrack \
    -e POSTGRES_DB=stagetrack_users \
    -p 5433:5432 \
    -d postgres:16