# Stagetrack.Reporting Module

The Reporting module provides comprehensive analytics and reporting capabilities for the Stagetrack WMS system, aggregating data from multiple modules to deliver actionable insights.

## Features

- **Cross-Module Reporting**: Aggregates data from Inventory, Orders, and Projects modules
- **Real-Time Analytics**: Live data queries with performance monitoring
- **Advanced Filtering**: Company, date range, category, and status filtering
- **Pagination Support**: Efficient handling of large datasets
- **Audit Trail**: Complete report generation logging
- **JWT Authentication**: Secure access with role-based authorization
- **Swagger Documentation**: Interactive API documentation

## API Endpoints

### Authentication Required
All endpoints require JWT authentication with `Admin` or `CompanyManager` roles.

### GET `/api/reporting/inventory-summary`
Get comprehensive inventory overview with key metrics.

**Query Parameters:**
- `companyId` (optional): Filter by company ID
- `dateFrom` (optional): Filter from date
- `dateTo` (optional): Filter to date

**Response:**
```json
{
  "success": true,
  "data": {
    "totalItems": 150,
    "activeItems": 120,
    "inactiveItems": 30,
    "totalValue": 25000.00,
    "averageWeight": 5.5,
    "itemsWithLowStock": 15,
    "itemsOutOfStock": 5,
    "itemsByCategory": {
      "Electronics": 50,
      "Clothing": 30,
      "Food": 70
    },
    "reportDate": "2024-01-15T10:00:00Z"
  }
}
```

### GET `/api/reporting/orders-summary`
Get orders overview with status breakdown and metrics.

**Query Parameters:**
- `companyId` (optional): Filter by company ID
- `dateFrom` (optional): Filter from date
- `dateTo` (optional): Filter to date

**Response:**
```json
{
  "success": true,
  "data": {
    "totalOrders": 500,
    "pendingOrders": 50,
    "receivedOrders": 100,
    "pickedOrders": 150,
    "packedOrders": 120,
    "shippedOrders": 80,
    "cancelledOrders": 0,
    "inboundOrders": 300,
    "outboundOrders": 200,
    "averageOrderValue": 150.00,
    "ordersByStatus": {
      "Pending": 50,
      "Received": 100,
      "Picked": 150
    },
    "ordersByType": {
      "Inbound": 300,
      "Outbound": 200
    },
    "reportDate": "2024-01-15T10:00:00Z"
  }
}
```

### GET `/api/reporting/project-activity`
Get project activity overview with status and recent projects.

**Query Parameters:**
- `companyId` (optional): Filter by company ID
- `dateFrom` (optional): Filter from date
- `dateTo` (optional): Filter to date

**Response:**
```json
{
  "success": true,
  "data": {
    "totalProjects": 25,
    "activeProjects": 15,
    "completedProjects": 8,
    "onHoldProjects": 2,
    "cancelledProjects": 0,
    "totalProjectValue": 50000.00,
    "averageProjectDuration": 45.5,
    "projectsByStatus": {
      "InProgress": 15,
      "Completed": 8,
      "OnHold": 2
    },
    "projectsByPriority": {
      "High": 10,
      "Medium": 12,
      "Low": 3
    },
    "recentProjects": [
      {
        "id": "project-guid",
        "name": "Warehouse Expansion",
        "status": "InProgress",
        "priority": "High",
        "createdAt": "2024-01-01T00:00:00Z",
        "completedAt": null,
        "taskCount": 15,
        "completedTasks": 8
      }
    ],
    "reportDate": "2024-01-15T10:00:00Z"
  }
}
```

### GET `/api/reporting/top-items`
Get top performing inventory items with pagination.

**Query Parameters:**
- `page` (default: 1): Page number
- `pageSize` (default: 50, max: 500): Page size
- `companyId` (optional): Filter by company ID
- `category` (optional): Filter by category
- `dateFrom` (optional): Filter from date
- `dateTo` (optional): Filter to date
- `sortBy` (optional): Sort field (name, sku, quantity, value, created)
- `sortOrder` (optional): Sort order (asc, desc)

**Response:**
```json
{
  "success": true,
  "data": {
    "page": 1,
    "pageSize": 50,
    "totalCount": 150,
    "totalPages": 3,
    "hasNextPage": true,
    "hasPreviousPage": false,
    "items": [
      {
        "id": "item-guid",
        "name": "Electronics Box",
        "sku": "ELEC-001",
        "totalQuantity": 100,
        "orderCount": 25,
        "totalValue": 5000.00,
        "averageOrderValue": 200.00,
        "category": "Electronics",
        "isActive": true
      }
    ]
  }
}
```

### GET `/api/reporting/stock-aging`
Get stock aging analysis to identify slow-moving inventory.

**Query Parameters:**
- `page` (default: 1): Page number
- `pageSize` (default: 50, max: 500): Page size
- `companyId` (optional): Filter by company ID
- `category` (optional): Filter by category
- `dateFrom` (optional): Filter from date
- `dateTo` (optional): Filter to date
- `sortBy` (optional): Sort field (name, sku, quantity, value, created)
- `sortOrder` (optional): Sort order (asc, desc)

**Response:**
```json
{
  "success": true,
  "data": {
    "page": 1,
    "pageSize": 50,
    "totalCount": 150,
    "totalPages": 3,
    "hasNextPage": true,
    "hasPreviousPage": false,
    "items": [
      {
        "id": "item-guid",
        "name": "Slow Moving Item",
        "sku": "SLOW-001",
        "currentStock": 50,
        "daysInStock": 120,
        "agingCategory": "90+ days",
        "stockValue": 2500.00,
        "lastMovementDate": "2024-01-10T00:00:00Z",
        "companyName": "Company Name"
      }
    ]
  }
}
```

## Database Schema

### ReportLogs Table (Local)
- `Id` (Guid, PK)
- `ReportType` (string, required)
- `UserId` (Guid, required)
- `UserName` (string, required)
- `GeneratedAt` (DateTime, required)
- `QueryParameters` (string, JSON)
- `ResultCount` (int, required)
- `ExecutionTime` (TimeSpan, required)

### Cross-Database Access
The module connects to multiple databases:
- **stagetrack_inventory**: Inventory items and stock levels
- **stagetrack_orders**: Orders and order lines
- **stagetrack_projects**: Projects and tasks
- **stagetrack_reporting**: Local reporting tables and logs

## Setup

1. **Database**: Ensure PostgreSQL is running on localhost:5433
2. **Connection Strings**: Update connection strings in `appsettings.Development.json`
3. **JWT**: Configure JWT secret in appsettings
4. **Dependencies**: Ensure other modules (Inventory, Orders, Projects) are running
5. **Run**: Execute `dotnet run` to start on port 5180

## Configuration

### Connection Strings
```json
{
  "ConnectionStrings": {
    "ReportingConnection": "Host=localhost;Port=5433;Database=stagetrack_reporting;Username=stagetrack;Password=stagetrack",
    "OrdersConnection": "Host=localhost;Port=5433;Database=stagetrack_orders;Username=stagetrack;Password=stagetrack",
    "InventoryConnection": "Host=localhost;Port=5433;Database=stagetrack_inventory;Username=stagetrack;Password=stagetrack",
    "ProjectsConnection": "Host=localhost;Port=5433;Database=stagetrack_projects;Username=stagetrack;Password=stagetrack"
  }
}
```

### JWT Configuration
```json
{
  "Jwt": {
    "Secret": "your-super-secret-jwt-key-with-at-least-32-characters",
    "Issuer": "Stagetrack",
    "Audience": "StagetrackReporting"
  }
}
```

## Validation Rules

- **Date Range**: DateFrom cannot be later than DateTo
- **Future Dates**: DateFrom and DateTo cannot be in the future
- **Sort Fields**: Valid options: name, sku, quantity, value, created
- **Sort Order**: Valid options: asc, desc
- **Page Size**: Maximum 500 items per page
- **Authentication**: Admin or CompanyManager roles required

## Error Handling

- **400 Bad Request**: Invalid query parameters or date ranges
- **401 Unauthorized**: Missing or invalid JWT token
- **403 Forbidden**: Insufficient role permissions
- **500 Internal Server Error**: Database connectivity issues

## Performance Features

- **Query Optimization**: Efficient LINQ queries with proper indexing
- **Pagination**: Skip/Take for large datasets
- **Connection Pooling**: Optimized database connections
- **Execution Time Logging**: Performance monitoring
- **Async Operations**: Non-blocking database queries

## Security

- JWT authentication required for all endpoints
- Role-based authorization (Admin/CompanyManager)
- Input validation and sanitization
- SQL injection prevention through Entity Framework
- Audit trail for all report generations

## Integration

- **Inventory Module**: Stock levels, categories, and aging analysis
- **Orders Module**: Order status, types, and metrics
- **Projects Module**: Project activity and task completion
- **Users Module**: JWT token validation and user context
- **Cross-Module**: Seamless data aggregation across modules

## Monitoring

- **Report Logs**: Complete audit trail of all report generations
- **Execution Times**: Performance monitoring for query optimization
- **Error Logging**: Comprehensive error tracking and debugging
- **User Activity**: Track which users generate which reports

## Usage Examples

### Get Inventory Summary for Last 30 Days
```bash
curl -X GET "http://localhost:5180/api/reporting/inventory-summary?dateFrom=2024-01-01&dateTo=2024-01-31" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### Get Top Items by Value (Descending)
```bash
curl -X GET "http://localhost:5180/api/reporting/top-items?sortBy=value&sortOrder=desc&pageSize=20" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### Get Stock Aging for Electronics Category
```bash
curl -X GET "http://localhost:5180/api/reporting/stock-aging?category=Electronics&sortBy=daysInStock&sortOrder=desc" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

The Reporting module provides a comprehensive analytics solution for warehouse management, enabling data-driven decision making across all aspects of the WMS system. 