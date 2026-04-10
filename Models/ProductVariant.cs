using System.ComponentModel.DataAnnotations;

namespace FitStyle.Models
{
    public class ProductVariant
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; }

        [Required]
        [RegularExpression("XS|S|M|L|XL", ErrorMessage = "Допустимые размеры: XS, S, M, L, XL")]
        public string Size { get; set; }

        [Required]
        [StringLength(30)]
        public string Color { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше 0")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
        public int Stock { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
