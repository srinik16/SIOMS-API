# SIOMS (Simple Inventory & Order Management System) REST API 

## 1. Overview
SIOMS is a .NET 8 web application providing both MVC views and a lightweight REST API for managing customers, products, and orders. It demonstrates clean separation of concerns with Entity Framework Core for data access and testable business validation logic in API controllers.

## 2. Features
- Manage Customers (CRUD)
- Manage Orders with validation and automatic total calculation
- Seed sample data in Development
- JSON enum serialization (names instead of numeric values)
- API + traditional MVC (Home views)
- Unit tests for key order scenarios

## 3. Tech Stack
- .NET 8
- ASP.NET Core (Controllers with Views + Web API)
- Entity Framework Core (SQL Server / LocalDB)
- xUnit test project

## 4. Project Structure
```
SIOMS/                Main web app
  Controllers/        API + MVC controllers
  Data/               EF Core DbContext + data abstraction
  Models/             Domain entities & view models
  Views/              Razor views for Home
  Program.cs          App bootstrap & seeding
Sioms.Tests/          Test project (xUnit)
```

## 5. Domain Model
- Customer: CustomerId, Name, Email, Phone, IsActive
- Product: ProductId, Name, UnitPrice, Category, StockQuantity, CreatedDate
- Order: OrderId, CustomerId, OrderDate, TotalAmount, Status (Pending|Confirmed|Cancelled), Items
- OrderItem: OrderItemId, OrderId, ProductId, Quantity, UnitPrice

## 6. API Endpoints
Base path: `/api`

### Customers
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/customers | List all customers |
| GET | /api/customers/{id} | Get customer by id |
| POST | /api/customers | Create customer |
| PUT | /api/customers/{id} | Update customer |
| DELETE | /api/customers/{id} | Delete customer |
Sample POST body:
```json
{
  "name": "Acme Corp",
  "email": "contact@acme.com",
  "phone": "+1234567890",
  "isActive": true
}
```

### Orders
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/orders | List all orders (with items) |
| GET | /api/orders/{id} | Get order by id |
| POST | /api/orders | Create order (validates & calculates total) |
| PUT | /api/orders/{id} | Replace order & items |
| DELETE | /api/orders/{id} | Delete order (blocked if Confirmed) |
Sample POST body:
```json
{
  "customerId": 1,
  "status": "Pending",
  "items": [
    { "productId": 1, "quantity": 2 }
  ]
}
```
Successful creation returns HTTP 201 with computed `totalAmount` and persisted `orderId`.

## 7. Business Rules
- Customer must exist and be active when creating/updating orders.
- Order must contain at least one item with `quantity > 0`.
- Each item must reference an existing Product; `unitPrice` is filled automatically.
- Status must be a valid `OrderStatus` enum value.
- Confirmed orders cannot be deleted.

## 8. Database & EF Core
- Uses SQL Server LocalDB by default (`SIOMSdb`).
- Development: `EnsureCreated()` + conditional seeding of Customers & Products.
- Production: `Migrate()` is invoked (ensure migrations are added).

### Creating Migrations
```
dotnet ef migrations add InitialCreate --project SIOMS --startup-project SIOMS
```
### Applying Migrations Manually
```
dotnet ef database update --project SIOMS --startup-project SIOMS
```

## 9. Running the Application
Restore & build:
```
dotnet restore
_dotnet build_
```
Run web app:
```
dotnet run --project SIOMS
```
Access:
- Home page (MVC): https://localhost:5001/ or https://localhost:7180/ (depending on Kestrel binding)
- API root example: GET https://localhost:7180/api/orders

## 10. Configuration
Connection string key: `SIOMSdb` (appsettings.*). Fallback uses LocalDB if not supplied.

## 11. JSON Serialization
Configured via `AddControllersWithViews().AddJsonOptions()`:
- Enum values serialized as strings
- Case-insensitive property matching
- Ignores cycles with `ReferenceHandler.IgnoreCycles`

## 12. Testing
Navigate to solution root:
```
dotnet test
```
Tests cover:
- Rejecting inactive customer orders
- Rejecting orders with no items
- Computing total amount for valid orders
- Preventing deletion of Confirmed orders
- Returning NotFound for invalid order id

## 13. Extensibility Ideas
- Add authentication & roles
- Implement pagination & filtering for lists
- Track product stock deductions per order
- Add DTOs & AutoMapper for cleaner API contracts
- Replace `EnsureCreated` with migrations in Development
- Add Razor Pages or enhanced UI for managing entities

## 14. Troubleshooting
- 404 on API: confirm URL includes `/api/` prefix.
- Model binding issues: verify enum casing (`"Pending"`).
- SQL errors: check connection string and apply migrations.

## 15. Contributing
Fork, create feature branch, submit PR. Keep changes focused.

## 16. License
(Choose a license e.g., MIT. Add the full text in a LICENSE file.)

## 17. Acknowledgements
Built with ASP.NET Core & EF Core.

---
Generated README for current codebase.
