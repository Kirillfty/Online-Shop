namespace OnlineShop.Database.Entity;

public class Product
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public List<Order> Orders { get; set; }
}