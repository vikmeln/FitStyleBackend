using System.ComponentModel.DataAnnotations;

namespace FitStyle.DTOs.Order
{
    public class CreateOrderDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "Заказ не может быть пустым")]
        public List<CreateOrderItemDto> Items { get; set; }
    }
}
