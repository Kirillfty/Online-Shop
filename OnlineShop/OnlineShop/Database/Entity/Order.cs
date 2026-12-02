namespace OnlineShop.Database.Entity;

public enum OrderStatus { Pending, Paid, Shipped, Cancelled }
public class Order
{
    public Guid Id { get; set; }
    public DateTime OrderDate { get; set; }
    public Guid CustomerId { get; set; }    
    public OrderStatus OrderStatus { get; set; }
    public User Customer { get; set; }
    
    public List<Product> Products { get; set; }
}