using FitStyle.Models;
using System.ComponentModel.DataAnnotations;

namespace FitStyle.DTOs.Product
{
    public class UpdateProductDto
    {
        [StringLength(100)]
        public string? Name { get; set; }
        [StringLength(500)]
        public string? Description { get; set; }
        public int? CategoryId { get; set; }
        public Gender? Gender { get; set; }
        [Url(ErrorMessage = "Некорректный URL изображения")]
        public string? ImageUrl { get; set; }
        public List<UpdateProductVariantDto>? Variants { get; set; }
    }
}
