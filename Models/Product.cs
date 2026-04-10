using System.ComponentModel.DataAnnotations;

namespace FitStyle.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Название не должно превышать 100 символов")]
        public string Name { get; set; }

        [Url(ErrorMessage = "Некорректный URL изображения")]
        public string ImageUrl { get; set; }

        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string Description { get; set; }

        [Required]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [Required]
        public Gender Gender { get; set; }

        public List<ProductVariant> Variants { get; set; } = new();
    }

    public enum Gender
    {
        Men,
        Women,
        Unisex
    }
}
