# ShopApi

A small REST API for an online shop, built with ASP.NET Core minimal APIs, Entity Framework Core and MySQL. It lists products, takes orders and keeps track of stock.

CORS is set up for a frontend running at `http://localhost:4200`, the default address of the Angular dev server.

## Tech stack

- .NET 10 (ASP.NET Core minimal APIs)
- Entity Framework Core 9 with the Pomelo MySQL provider
- MySQL

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A running MySQL server
- The EF Core command-line tool:

  ```powershell
  dotnet tool install --global dotnet-ef --version "9.*"
  ```

### 1. Clone the repository

```powershell
git clone https://github.com/justdebugit1-cloud/ShopApi.git
cd ShopApi
```

### 2. Set the connection string

The connection string is not in the repository. Save your own with .NET user secrets, replacing `YOUR_PASSWORD`:

```powershell
dotnet user-secrets set "ConnectionStrings:Default" 'Server=localhost;Port=3306;Database=shopdb;User=root;Password=YOUR_PASSWORD;'
```

### 3. Create the database

This creates the tables and adds four sample products:

```powershell
dotnet ef database update
```

### 4. Run the API

```powershell
dotnet run --launch-profile http
```

The API runs at `http://localhost:5003`. Open `http://localhost:5003/api/products` to check that it works.

## Endpoints

| Method | URL                  | Description                            | Responses    |
| ------ | -------------------- | -------------------------------------- | ------------ |
| GET    | `/api/products`      | List all products, sorted by name      | `200`        |
| GET    | `/api/products/{id}` | Get one product                        | `200`, `404` |
| GET    | `/api/orders`        | List all orders and items, newest first | `200`        |
| POST   | `/api/orders`        | Place an order                         | `201`, `400` |

### Placing an order

```http
POST http://localhost:5003/api/orders
Content-Type: application/json

{
  "customerName": "Test Customer",
  "email": "test@mail.com",
  "address": "1 Debug Street",
  "city": "Pune",
  "postalCode": "411001",
  "deliveryDate": "2027-02-15",
  "paymentMethod": "Card",
  "items": [
    { "productId": 1, "quantity": 2 },
    { "productId": 3, "quantity": 1 }
  ]
}
```

- Prices and the order total are worked out on the server from the product data.
- Stock goes down when an order is placed.
- The API returns `400` if the cart is empty, a product doesn't exist, a quantity is below 1, or there isn't enough stock.
- `paymentMethod` is only stored. No payment is taken.

You can send these requests from [ShopApi.http](ShopApi.http) in Visual Studio, or in VS Code with the REST Client extension.

## Project structure

```text
ShopApi/
├── Data/AppDbContext.cs     Database context and sample products
├── Migrations/              EF Core migrations
├── Models/                  Product, Order and request models
├── Program.cs               App setup and endpoints
└── ShopApi.http             Sample requests
```

## Troubleshooting

| Error | Cause |
| ----- | ----- |
| `Access denied for user 'root'@'localhost' (using password: YES)` | The MySQL password in your connection string is wrong. |
| `Access denied for user ''@'localhost' (using password: NO)` | No connection string was found. Repeat step 2. |

These errors can also appear when you run `dotnet ef` commands, because the app connects to MySQL at startup to detect the server version.

## Limitations

The API has no authentication, so anyone who can reach it can read every order, including customer names and addresses. Add authentication before you deploy it.
