using FitStyle.Models;
using System.ComponentModel.DataAnnotations;

namespace FitStyle.DTOs.Order
{
    public class ChangeOrderStatusDto
    {
        [Required]
        public OrderStatus Status { get; set; }
    }
}
