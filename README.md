# WebEcommerce API

A simple RESTful Web API built with **ASP.NET Core 8** and **Entity Framework Core**, implementing the **Repository Pattern** for clean architecture. This was my first time building an API — a foundational e-commerce backend with full CRUD operations for product management.

## Tech Stack

| Technology | Version |
|---|---|
| ASP.NET Core | 8.0 |
| Entity Framework Core | 8.0.27 |
| EF Core SQL Server | 8.0.27 |
| EF Core Tools | 8.0.27 |
| Swashbuckle (Swagger) | 6.6.2 |
| Database | Microsoft SQL Server (LocalDB / Express) |

## Project Structure

```
WebEcommerce/
├── Controllers/
│   └── ProductsController.cs       # API endpoints for products
├── Data/
│   └── AppDbContext.cs             # EF Core database context
├── Migrations/
│   ├── 20260523125637_firstone.cs  # Initial migration
│   └── AppDbContextModelSnapshot.cs
├── Models/
│   └── Product.cs                  # Product entity model
├── Repositories/
│   ├── Interfaces/
│   │   └── IProductRepository.cs   # Repository contract
│   └── ProductRepository.cs        # Repository implementation
├── appsettings.json                # Configuration & connection string
└── Program.cs                      # App entry point & DI setup
```

---

## Architecture — Repository Pattern

This project uses the **Repository Pattern** to decouple data access logic from the controller layer.

```
Controller  →  IProductRepository (interface)  →  ProductRepository  →  AppDbContext  →  SQL Server
```

- **IProductRepository** defines the CRUD contract
- **ProductRepository** implements it using EF Core
- **ProductsController** depends only on the interface (injected via DI)

This makes the codebase easier to test and maintain — you can swap out the data source without touching the controller.

---

## Data Model

### `Product`

| Field | Type | Description |
|---|---|---|
| `Id` | `int` | Auto-incremented primary key |
| `Name` | `string` | Product name (required) |
| `Price` | `decimal(18,2)` | Product price |
| `Description` | `string` | Product description (required) |

---

## API Endpoints

Base URL: `/api/products`

| Method | Endpoint | Description | Response |
|---|---|---|---|
| `GET` | `/api/products` | Get all products | `200 OK` |
| `GET` | `/api/products/{id}` | Get product by ID | `200 OK` / `404 Not Found` |
| `POST` | `/api/products` | Create a new product | `201 Created` |
| `PUT` | `/api/products` | Update an existing product | `200 OK` / `404 Not Found` |
| `DELETE` | `/api/products/{id}` | Delete a product by ID | `204 No Content` / `404 Not Found` |

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQL Server Express
- Visual Studio 2022 (or VS Code with C# extension)

### 1. Clone the Repository

```bash
git clone https://github.com/your-username/WebEcommerce.git
cd WebEcommerce
```

### 2. Configure the Connection String

Open `appsettings.json` and update the `DefaultConnection` to point to your SQL Server instance:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=YOUR_SERVER\\SQLEXPRESS;Initial Catalog=EcommerceWeb;Integrated Security=True;Trust Server Certificate=True;"
}
```

### 3. Apply Migrations

```bash
dotnet ef database update
```

This will create the `EcommerceWeb` database and the `Products` table automatically.

### 4. Run the Application

```bash
dotnet run
```

### 5. Explore the API

Once running, open your browser and navigate to:

```
https://localhost:{port}/swagger
```

Swagger UI is enabled in development mode and lets you test all endpoints interactively.

---

## Example Requests

### Create a Product

```http
POST /api/products
Content-Type: application/json

{
  "name": "Wireless Headphones",
  "price": 49.99,
  "description": "Bluetooth over-ear headphones with noise cancellation"
}
```
### Get All Products

```http
GET /api/products
```
### Update a Product

```http
PUT /api/products
Content-Type: application/json

{
  "id": 1,
  "name": "Wireless Headphones Pro",
  "price": 79.99,
  "description": "Upgraded version with longer battery life"
}
```

### Delete a Product

```http
DELETE /api/products/1
```

---

## Dependency Injection Setup

Services are registered in `Program.cs`:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProductRepository, ProductRepository>();
```

`AddScoped` means a new repository instance is created per HTTP request — the standard lifetime for EF Core contexts.

---

## What I Learned

This was my first API project. Key concepts I practiced:

- Setting up **ASP.NET Core Web API** from scratch
- Using **Entity Framework Core** with Code-First migrations
- Implementing the **Repository Pattern** with interfaces
- Dependency Injection in .NET
- Structuring a project with **Controllers / Models / Data / Repositories**
- Documenting and testing endpoints with **Swagger / OpenAPI**

---

## Future Improvements

- Add more models (e.g. `Category`, `Order`, `User`)
- Implement authentication with **JWT**
- Add input validation with **Data Annotations** or **FluentValidation**
- Write unit tests using **xUnit** and mocked repositories
- Add pagination to the `GetAll` endpoint
- Deploy to **Azure App Service**
