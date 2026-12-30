using Microsoft.EntityFrameworkCore;
namespace ShopApi.Models;

public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public DateOnly DeliveryDate { get; set; }
    public string PaymentMethod { get; set; } = "";
    [Precision(10, 2)]
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderItem> Items { get; set; } = [];
}
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    [Precision(10, 2)]
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}