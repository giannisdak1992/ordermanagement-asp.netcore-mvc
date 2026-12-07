# Order Management App

A role-based order management web application built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core** and **SQL Server**.

Customers place orders from the product catalog, administrators monitor the business and assign orders to staff, and staff members handle the orders assigned to them. Stock is checked and reserved **atomically** on every order, so concurrent customers can never buy the same last item.

## ✨ Features

### Customers

- Self-registration with server-side validation (strong password policy, 9-digit Greek tax ID (AFM), phone and address checks)
- Create orders with multiple line items from the available products
- Stock validation with clear, user-friendly error messages on the order form
- View order history and order details with line totals and grand total

### Administrators

- **Dashboard** with key metrics: total orders, customers, staff and total revenue
- **Order search** by order ID, customer AFM, date range and assigned staff
- **Assign orders** to active staff members
- **User management**: paginated user list with filters by username, email and role

### Staff

- Registration as a staff member
- Personal view of the orders assigned to them

### Security

- Cookie-based authentication with a 30-minute session
- Role-based authorization (`Admin`, `Staff`, `Customer`) through `[Authorize(Roles = ...)]`
- Passwords hashed with **BCrypt**
- Anti-forgery tokens on forms
- **No secrets in source control**: the connection string and the initial admin credentials live in [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets)

---

## 🧠 Engineering Highlights

### Concurrency-safe order creation

A naive "read stock → check → write stock" flow lets two customers who order the last item at the same time **both** succeed (overselling). Here, the check and the decrement happen in a **single atomic SQL statement**:

```sql
UPDATE Inventories
SET Stock = Stock - @qty
WHERE ProductId = @id AND Stock >= @qty
```

If no row is updated, there was not enough stock. The whole order (all stock updates plus the order insert) runs inside an **explicit database transaction**, so if any item fails, every previous stock change is rolled back.

### Database seeding

In Development, a seeder creates an **admin user** (credentials from User Secrets) and **sample products with stock** on first run, so the app can be tried right after cloning. It is idempotent: it only adds data that does not already exist.

### Clean dependency injection

Services receive their dependencies (`IUnitOfWork`, `ILogger<T>`) through their constructors. The logging provider (Serilog) is configured in one place only, `Program.cs`.

---

## 🏗️ Architecture

The project follows a layered architecture that keeps responsibilities separate:

```
Controllers  →  Services  →  Unit of Work / Repositories  →  EF Core DbContext  →  SQL Server
    ↑              ↑
  Views          DTOs
```

| Layer            | Responsibility                                                                                                                                     |
| ---------------- | -------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Controllers**  | Handle HTTP requests, authorization and view selection                                                                                             |
| **Services**     | Business logic (order creation, stock handling, staff assignment, search) behind interfaces, exposed through a single `IApplicationService` facade |
| **Repositories** | Data access through a generic `BaseRepository<T>` plus entity-specific repositories                                                                |
| **Unit of Work** | Groups repositories, commits changes with `SaveAsync()` and starts transactions                                                                    |
| **DTOs**         | Input/output models with Data Annotations validation                                                                                               |
| **Exceptions**   | Custom application exceptions (`EntityNotFoundException`, `EntityAlreadyExistsException`, `InvalidArgumentException`, etc.)                        |

### Design patterns used

- Repository pattern and generic repository
- Unit of Work
- Service layer with dependency injection
- Facade (`IApplicationService`)
- DTO pattern
- Dynamic predicate building (`Expression<Func<T, bool>>`) for filtering and pagination

---

## 🗄️ Data Model

| Entity      | Description                                                                                    |
| ----------- | ---------------------------------------------------------------------------------------------- |
| `User`      | Login credentials, personal info and role (`Admin` / `Staff` / `Customer`)                     |
| `Customer`  | One-to-one with `User`: phone, address, city, AFM                                              |
| `Staff`     | One-to-one with `User`, with an active/inactive flag                                           |
| `Product`   | Product description (unique) and price                                                         |
| `Inventory` | Stock quantity per product                                                                     |
| `Order`     | Belongs to a customer, optionally assigned to a staff member; total is computed from its items |
| `OrderItem` | Product, quantity and unit price captured at order time                                        |

All entities inherit from `BaseEntity` (`Id`, `InsertedAt`, `ModifiedAt`), with timestamps generated by the database. Unique indexes protect usernames, emails, AFM and phone numbers. Monetary values use an explicit `decimal(18,2)` precision.

---

## 🛠️ Tech Stack

- **Backend:** C#, ASP.NET Core MVC (.NET 10)
- **ORM:** Entity Framework Core 10 (code-first migrations)
- **Database:** Microsoft SQL Server / SQL Server Express
- **Security:** Cookie authentication, BCrypt.Net, User Secrets
- **Logging:** Serilog (console and daily rolling log files)
- **Frontend:** Razor Views, Bootstrap, jQuery Validation

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQL Server Express
- Visual Studio 2026, VS Code or any editor (the .NET CLI is enough)

### 1. Clone the repository

```bash
git clone https://github.com/giannisdak1992/ordermanagement-asp.netcore-mvc.git
cd ordermanagement-asp.netcore-mvc/OrderManagementApp
```

### 2. Configure User Secrets

The connection string and the initial admin account are **not** stored in the repository. Set them with User Secrets:

```bash
# Database connection (example uses Windows Authentication)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\sqlexpress;Database=OrderManagementMvc;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True"

# Initial admin account, created automatically on first run
dotnet user-secrets set "SeedAdmin:Username" "admin"
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"
dotnet user-secrets set "SeedAdmin:Password" "<choose-a-strong-password>"
```

In Visual Studio you can also right-click the project → **Manage User Secrets** and edit `secrets.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\sqlexpress;Database=OrderManagementMvc;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True"
  },
  "SeedAdmin": {
    "Username": "admin",
    "Email": "admin@example.com",
    "Password": "<choose-a-strong-password>"
  }
}
```

### 3. Create the database

```bash
dotnet tool install --global dotnet-ef   # if not already installed
dotnet ef database update
```

### 4. Run the application

```bash
dotnet run
```

Then open `https://localhost:5001` (or `http://localhost:5241`). The app starts at the login page.

On the first run (in Development), the seeder creates:

- the **admin** user from your `SeedAdmin` secrets,
- **8 sample products** with stock.

Log in with the admin credentials, or register as a customer and place an order.

> User Secrets are loaded only in the **Development** environment. In production, provide the connection string through an environment variable, e.g. `ConnectionStrings__DefaultConnection`.

---

## 📁 Project Structure

```
OrderManagementApp/
├── Controllers/       # Admin, Customer, Staff, User, Order, Home
├── Core/
│   ├── Enums/         # UserRole
│   └── Filters/       # Search & filter DTOs
├── Data/              # Entities, DbContext and database seeder
├── DTO/               # Request/response models with validation
├── Exceptions/        # Custom application exceptions
├── Migrations/        # EF Core migrations
├── Models/            # View models, pagination result
├── Repositories/      # Generic & specific repositories, Unit of Work
├── Security/          # BCrypt password hashing utility
├── Services/          # Business logic layer
├── Views/             # Razor views
└── wwwroot/           # Static files (CSS, JS, libraries)
```

---

## 🔮 Possible Improvements

- Admin pages for managing products and inventory
- Order status workflow (Pending → Processing → Shipped → Delivered)
- Keep the selected items on the order form after a validation error
- Unit and integration tests (xUnit)
- Docker support

---

## 👤 Author

**[Ioannis Ntakoumis]**: [GitHub](https://github.com/giannisdak1992)
