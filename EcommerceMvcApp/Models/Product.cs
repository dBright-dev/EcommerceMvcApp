using System.ComponentModel.DataAnnotations;

namespace EcommerceMvcApp.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Product Name")]
        public string Name { get; set; } = string.Empty;

        [DataType(DataType.Currency)]
        public decimal Price { get; set; }
    }
}
