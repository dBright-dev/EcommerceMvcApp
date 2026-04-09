using System.ComponentModel.DataAnnotations;

namespace EcommerceMvcApp.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        [Range(1, 100)]
        public int Quantity { get; set; }

        public decimal TotalPrice => Product.Price * Quantity;
    }
}
