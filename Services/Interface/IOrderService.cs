using FitStyle.DTOs.Order;
using FitStyle.Models;

namespace FitStyle.Services.Interface
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateOrderAsync(string userId, CreateOrderDto dto);
        Task<List<OrderResponseDto>> GetUserOrdersAsync(string userId);
        Task<List<OrderResponseDto>> GetAllOrdersAsync();
        Task<OrderResponseDto> GetOrderByIdAsync(int orderId, string userId, bool isAdmin);
        Task ChangeStatusAsync(int orderId, OrderStatus newStatus);
        Task CancelOrderAsync(int orderId, string userId);
    }
}
