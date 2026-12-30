using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Models;

var builder = WebApplication.CreateBuilder(args);

var cs = builder.Configuration.GetConnectionString("Default");
    builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseMySql(cs, ServerVersion.AutoDetect(cs)));

builder.Services.AddCors(o => o.AddPolicy("ng", p =>
    p.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors("ng");

// ---------- Products ----------
var products = app.MapGroup("/api/products");

products.MapGet("/", async (AppDbContext db) =>
    await db.Products.OrderBy(p => p.Name).ToListAsync());

products.MapGet("/{id:int}", async (int id, AppDbContext db) =>
    await db.Products.FindAsync(id) is { } p ? Results.Ok(p) : Results.NotFound());

// ---------- Orders ----------
var orders = app.MapGroup("/api/orders");

orders.MapGet("/", async (AppDbContext db) =>
    await db.Orders.Include(o => o.Items)
    .OrderByDescending(o => o.CreatedAt).ToListAsync());

orders.MapPost("/", async (CreateOrderRequest req, AppDbContext db) =>
{
    if (req.Items.Count == 0) return Results.BadRequest("Your cart is empty.");

    var order = new Order
    {
    CustomerName = req.CustomerName, Email = req.Email,
    Address = req.Address, City = req.City, PostalCode = req.PostalCode,
    DeliveryDate = req.DeliveryDate, PaymentMethod = req.PaymentMethod,
    CreatedAt = DateTime.UtcNow,
    };

    foreach (var line in req.Items)
    {
        var product = await db.Products.FindAsync(line.ProductId);
        if (product is null || line.Quantity < 1 || product.Stock < line.Quantity)
            return Results.BadRequest($"Product {line.ProductId} is not available.");

        product.Stock -= line.Quantity;
        order.Items.Add(new OrderItem
        {
            ProductId = product.Id, ProductName = product.Name,
            UnitPrice = product.Price, Quantity = line.Quantity,
        });
    }

    order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);
    db.Orders.Add(order);
    await db.SaveChangesAsync();
    return Results.Created($"/api/orders/{order.Id}", order);
});

app.Run();