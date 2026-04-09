using System.ComponentModel.DataAnnotations;

namespace EcommerceMvcApp.Models
{
    public class CartViewModel
    {
        public List<CartItem> Items { get; set; } = new();

        [DataType(DataType.Currency)]
        public decimal GrandTotal => Items.Sum(i => i.TotalPrice);

    }
}
