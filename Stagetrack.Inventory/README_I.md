# 📦 Stagetrack.Inventory – Warehouse Inventory Management Module

**Stagetrack.Inventory** is a modular backend component of the Stagetrack WMS ecosystem, designed for advanced warehouse inventory management. It enables tracking of physical attributes, environmental requirements, and item identification via barcode or RFID — making it ideal for automation, logistics, and smart warehouse solutions.

---

## ✅ Features Overview

### 🧱 1. Domain Model: `InventoryItem`
Each item includes:
- **🔍 Identification**: `SKU`, `Barcode`, `RfidTag`, `BatchNumber`, `SerialNumber`
- **📐 Dimensions** (in mm): `LengthMm`, `WidthMm`, `HeightMm`
- **⚖️ Weight** (kg): `WeightKg`
- **🌡️ Temperature Requirements**: `StorageTemperatureMinC`, `StorageTemperatureMaxC`
- **⏳ Lifecycle Tracking**: `EntryDate`, `ExitDate`, `ExpirationDate`
- **📦 Handling & Packaging**: `HandlingInstructions`, `PalletType`, `MaxStackingHeightMm`
- **🏢 Ownership**: `OwnerCompanyId`
- **🟢 IsActive**: For soft-deletion support

### 🗃️ 2. Database Configuration
- PostgreSQL database: `stagetrack_inventory`
- Entity Framework Core with migration support
- Unique constraint on `SKU`
- Local connection: `localhost:5433`

### 📡 3. API Endpoints
- `POST /api/inventory` – Create item
- `GET /api/inventory` – List items (with filters)
- `GET /api/inventory/{id}` – Retrieve by ID
- `PUT /api/inventory/{id}` – Update item
- `DELETE /api/inventory/{id}` – Soft delete (set `IsActive = false`)

Supports query filters:
- `companyId`, `sku`, `name`, `isActive`, `pageNumber`, `pageSize`

### 🔄 4. DTOs & AutoMapper
- `CreateInventoryItemDto`, `UpdateInventoryItemDto`, `InventoryItemDto`
- Automapped between domain models and DTOs

### ✅ 5. Validation (FluentValidation)
- Required: `Name`, `SKU`, dimensions, `WeightKg`
- SKU must be unique
- Positive values enforced
- Temperature logic: Min < Max
- String length limits for stability

### 🧩 6. Architecture
- Clean layered design:
  - `Controllers`, `DTOs`, `Services`, `Repositories`, `Mapping`
- Uses Dependency Injection
- Implements Repository pattern
- Includes seeded sample data on first run

### 🔍 7. Search & Filtering
- Filter by `CompanyId`, `SKU`, `Name`, `IsActive`
- Default pagination: `pageSize = 20`, `pageNumber = 1`
- Max limit: `pageSize = 250`
- Results sorted by `CreatedAt` (newest first)

### 📊 8. Pagination & Query Validation
- LINQ with `Skip` / `Take` and efficient `Count` queries
- All query params validated and clamped to safe limits
- Fallback defaults and max limits protect performance
- API responses include pagination metadata

---

## 🚀 How to Run

### 🔧 Prerequisites
- .NET 8 SDK
- PostgreSQL on `localhost:5433`

### 🐳 Using Docker (Recommended)
```bash
docker run --name stagetrack-postgres \
  -e POSTGRES_USER=stagetrack \
  -e POSTGRES_PASSWORD=stagetrack \
  -e POSTGRES_DB=stagetrack_inventory \
  -p 5433:5432 \
  -d postgres:16
```

### ▶️ Run the App
```bash
cd Stagetrack.Inventory
dotnet run
```

Then open 👉 [http://localhost:5181/swagger](http://localhost:5181/swagger)

---

📘 **Part of the Stagetrack WMS Suite**
Designed for modular deployment and scalability in warehouse and logistics environments.