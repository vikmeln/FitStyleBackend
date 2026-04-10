using System.ComponentModel.DataAnnotations;

namespace FitStyle.DTOs.Order
{
    public class CreateOrderItemDto
    {
        [Required]
        public int ProductVariantId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть минимум 1")]
        public int Quantity { get; set; }
    }
}
