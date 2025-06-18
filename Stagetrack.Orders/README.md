# 📦 Stagetrack.Orders Module

The Orders module handles the registration, tracking, and processing of both inbound and outbound warehouse orders in the Stagetrack WMS system.

## 🔝 Features

- 📋 **Order Management**: Create, view, update, and cancel orders
- 🔄 **Order Types**: Support for Inbound and Outbound workflows
- 📈 **Status Tracking**: Track full lifecycle with status transitions
- 📦 **Line Items**: Manage items and quantities in each order
- 🕓 **Audit Trail**: Full order event history for traceability
- 🔍 **Filtering & Pagination**: Advanced querying for large datasets
- 🔐 **JWT Authentication**: Secure access control
- 🧩 **Company Isolation**: Multi-tenant architecture support
- ✅ **Inventory Validation**: Ensures items exist before processing orders

## Order Status Flow

### Inbound Orders
```
Pending → Received → Picked → Packed → Shipped
```

### Outbound Orders
```
Pending → Picked → Packed → Shipped
```

### Cancellation
Orders can be cancelled at any stage except when already shipped.

## 🚀 API Endpoints

### Authentication Required
All endpoints require JWT authentication with `Admin` or `Employee` roles for write operations.

### POST `/api/orders`
Create a new order with line items.

**Request Body:**
```json
{
  "orderNumber": "INB-2024-002",
  "type": "Inbound",
  "sourceCompanyId": "company-guid",
  "destinationCompanyId": "company-guid",
  "expectedArrivalDate": "2024-01-15T10:00:00Z",
  "barcode": "INB002",
  "orderLines": [
    {
      "inventoryItemId": "item-guid",
      "quantityOrdered": 10,
      "storageLocationId": "location-guid"
    }
  ]
}
```

**Validation:**
- Order number must be unique
- Inventory item IDs must exist and be active in the Inventory module (checked via cross-module validation)
- Quantities must be positive
- Order must have at least one line item

### GET `/api/orders`
Get paginated orders with filtering.

**Query Parameters:**
- `page` (default: 1)
- `pageSize` (default: 50, max: 500)
- `type` (Inbound/Outbound)
- `status` (Pending/Received/Picked/Packed/Shipped/Cancelled)
- `companyId` (filter by company)
- `dateFrom` (filter by creation date)
- `dateTo` (filter by creation date)
- `isCancelled` (true/false)

### GET `/api/orders/{id}`
Get order by ID with all line items and events.

### PUT `/api/orders/{id}/status`
Update order status.

**Request Body:**
```json
{
  "status": "Picked",
  "note": "Order picked for processing"
}
```

### DELETE `/api/orders/{id}`
Cancel an order (soft delete).

## Database Schema

### Orders Table
- `Id` (Guid, PK)
- `OrderNumber` (string, unique)
- `Type` (OrderType enum)
- `Status` (OrderStatus enum)
- `SourceCompanyId` (Guid?)
- `DestinationCompanyId` (Guid?)
- `ExpectedArrivalDate` (DateTime?)
- `PlannedShipDate` (DateTime?)
- `CreatedAt` (DateTime)
- `UpdatedAt` (DateTime)
- `CreatedByUserId` (Guid)
- `Barcode` (string?)
- `IsCancelled` (bool)

### OrderLines Table
- `Id` (Guid, PK)
- `OrderId` (Guid, FK)
- `InventoryItemId` (Guid, FK)
- `QuantityOrdered` (int)
- `QuantityProcessed` (int)
- `StorageLocationId` (Guid?)

### OrderEvents Table
- `Id` (Guid, PK)
- `OrderId` (Guid, FK)
- `Timestamp` (DateTime)
- `Action` (string)
- `Note` (string?)
- `UserId` (Guid?)

## ⚙️ Setup Instructions

1. 🐘 **PostgreSQL**: Make sure PostgreSQL is running on `localhost:5433`
2. 🔧 **Connection String**: Configure `appsettings.Development.json` with DB credentials
3. 🔑 **JWT Secret**: Set up your JWT settings in `appsettings`
4. 📦 **Inventory Module**: Should be running and contain items for full functionality
5. ▶️ **Run App**: Launch with `dotnet run` — app runs on port **5180**

## Seed Data

The module includes intelligent seeding:
- **Orders**: Always creates sample inbound and outbound orders
- **Order Lines**: Only created if valid inventory items exist
- **Inventory Integration**: Attempts to connect to inventory database for valid item IDs
- **Fallback**: If inventory database is unavailable, orders are created without lines
- **Audit Trail**: Complete order events for all seeded orders

## ✅ Validation Rules

- Order numbers must be unique
- Order types must be valid (Inbound/Outbound)
- Status transitions must follow logical flow
- Quantities must be positive
- Orders must have at least one line item
- **Inventory items must exist and be active** — validated through real-time check with the Inventory module

## ⚠️ Error Handling

- **Foreign Key Violations**: Prevented through inventory validation
- **Database Connectivity**: Graceful handling of inventory database unavailability
- **Invalid Data**: Comprehensive validation with meaningful error messages
- **Status Transitions**: Business rule enforcement

## 🔐 Security

- JWT authentication required for all endpoints
- Role-based authorization (Admin/Employee for write operations)
- Company-based data isolation (configurable)
- Input validation with FluentValidation
- Inventory item existence validation

## 🔗 Integration

- **Inventory Module**: Validates inventory item existence
- **Users Module**: JWT token validation
- **Database**: PostgreSQL with proper foreign key constraints
- **Cross-Module**: Safe seeding that doesn't break if other modules are unavailable