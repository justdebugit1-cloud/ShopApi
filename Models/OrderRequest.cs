namespace ShopApi.Models;
public record OrderItemRequest(int ProductId, int Quantity);
public record CreateOrderRequest(string CustomerName, string Email, string Address, string City,string PostalCode,
 DateOnly DeliveryDate, string PaymentMethod,List<OrderItemRequest> Items);