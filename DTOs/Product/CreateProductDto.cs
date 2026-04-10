using FitStyle.Models;
using System.ComponentModel.DataAnnotations;

namespace FitStyle.DTOs.Product
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Название обязательно")]
        [StringLength(100, ErrorMessage = "Название не должно превышать 100 символов")]
        public string Name { get; set; } = string.Empty;
        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string? Description { get; set; }
        [Url(ErrorMessage = "Некорректный URL изображения")]
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public Gender Gender { get; set; }
        public List<CreateProductVariantDto> Variants { get; set; } = new();
    }
}
