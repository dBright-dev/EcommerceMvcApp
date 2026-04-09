using EcommerceMvcApp.Models;

public class StoreService
{
    public List<Product> Products { get; } = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 18000 },
        new Product { Id = 2, Name = "Phone", Price = 9000 },
        new Product { Id = 3, Name = "Tablet", Price = 5500 }
    };

    public List<CartItem> Cart { get; set; } = new();
}
