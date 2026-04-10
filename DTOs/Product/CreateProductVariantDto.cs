using System.ComponentModel.DataAnnotations;

namespace FitStyle.DTOs.Product
{
    public class CreateProductVariantDto
    {
        public string Size { get; set; }
        public string Color { get; set; }
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
    }
}
