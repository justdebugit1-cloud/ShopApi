using Microsoft.EntityFrameworkCore;
namespace ShopApi.Models;
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    [Precision(10, 2)]
    public decimal Price { get; set; }
    public string Category { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public int Stock { get; set; }
}