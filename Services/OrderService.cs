using FitStyle.DTOs.Order;
using FitStyle.Exceptions;
using FitStyle.Models;
using FitStyle.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace FitStyle.Services
{
    public class OrderService : IOrderService
    {
        private readonly AuthDbContext _context;

        public OrderService(AuthDbContext context)
        {
            _context = context;
        }

        public async Task<OrderResponseDto> CreateOrderAsync(string userId, CreateOrderDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            if (dto.Items == null || !dto.Items.Any())
                throw new ConflictException("Заказ не может быть пустым");
            var order = new Order
            {
                UserId = userId,
                Status = OrderStatus.Created,
                CreatedAt = DateTime.UtcNow,
                TotalPrice = 0
            };
            _context.Orders.Add(order);
            foreach (var item in dto.Items)
            {
                var variant = await _context.ProductVariants.Include(v => v.Product).FirstOrDefaultAsync(v => v.Id == item.ProductVariantId);

                if (variant == null)
                    throw new NotFoundException($"Вариант товара с ID {item.ProductVariantId} не найден");

                if (!variant.IsActive)
                    throw new ConflictException("Товар недоступен");

                if (variant.Stock < item.Quantity)
                    throw new ConflictException("Недостаточно товара на складе");

                variant.Stock -= item.Quantity;

                var orderItem = new OrderItem
                {
                    Order = order,
                    ProductVariantId = variant.Id,
                    Quantity = item.Quantity,
                    PriceAtPurchase = variant.Price
                };
                _context.OrderItems.Add(orderItem);
                order.TotalPrice += variant.Price * item.Quantity;
            }
            await _context.SaveChangesAsync();
            var savedOrder = await _context.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == order.Id);
            if (savedOrder == null)
                throw new Exception("Ошибка сохранения заказа");
            await transaction.CommitAsync();
            return MapOrder(savedOrder);
        }

        public async Task<List<OrderResponseDto>> GetUserOrdersAsync(string userId)
        {
            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                .ToListAsync();
            return orders.Select(MapOrder).ToList();
        }

        public async Task<List<OrderResponseDto>> GetAllOrdersAsync()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ToListAsync();
            return orders.Select(MapOrder).ToList();
        }

        public async Task<OrderResponseDto> GetOrderByIdAsync(int orderId, string userId, bool isAdmin)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
                throw new NotFoundException("Заказ не найден");
            if (!isAdmin && order.UserId != userId)
                throw new ForbiddenException("Нет доступа к этому заказу");
            return MapOrder(order);
        }

        public async Task ChangeStatusAsync(int orderId, OrderStatus newStatus)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
                throw new NotFoundException("Заказ не найден");
            if (order.Status == OrderStatus.Completed || order.Status == OrderStatus.Cancelled)
                throw new ConflictException("Нельзя изменить финальный статус");
            if (!IsValidTransition(order.Status, newStatus))
                throw new ConflictException($"Нельзя изменить статус с {order.Status} на {newStatus}");
            if (newStatus == OrderStatus.Cancelled)
            {
                foreach (var item in order.OrderItems)
                {
                    var variant = await _context.ProductVariants.FindAsync(item.ProductVariantId);
                    if (variant != null)
                        variant.Stock += item.Quantity;
                }
            }
            order.Status = newStatus;
            await _context.SaveChangesAsync();
        }

        public async Task CancelOrderAsync(int orderId, string userId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
                throw new NotFoundException("Заказ не найден");
            if (order.UserId != userId)
                throw new ForbiddenException("Нет доступа к этому заказу");
            if (order.Status == OrderStatus.Shipped || order.Status == OrderStatus.Completed)
                throw new ConflictException("Нельзя отменить отправленный или завершённый заказ");
            if (order.Status == OrderStatus.Cancelled)
                throw new ConflictException("Заказ уже отменён");
            foreach (var item in order.OrderItems)
            {
                var variant = await _context.ProductVariants.FindAsync(item.ProductVariantId);
                if (variant != null)
                    variant.Stock += item.Quantity;
            }

            order.Status = OrderStatus.Cancelled;
            await _context.SaveChangesAsync();
        }

        private static OrderResponseDto MapOrder(Order order)
        {
            return new OrderResponseDto
            {
                Id = order.Id,
                Status = order.Status.ToString(),
                TotalPrice = order.TotalPrice,
                CreatedAt = order.CreatedAt,
                Items = order.OrderItems.Select(i => new OrderItemResponseDto
                {
                    ProductVariantId = i.ProductVariantId,
                    Quantity = i.Quantity,
                    PriceAtPurchase = i.PriceAtPurchase
                }).ToList()
            };
        }

        private bool IsValidTransition(OrderStatus current, OrderStatus next)
        {
            return current switch
            {
                OrderStatus.Created => next == OrderStatus.Paid || next == OrderStatus.Cancelled,
                OrderStatus.Paid => next == OrderStatus.Shipped || next == OrderStatus.Cancelled,
                OrderStatus.Shipped => next == OrderStatus.Completed,
                OrderStatus.Completed => false,
                OrderStatus.Cancelled => false,
                _ => false
            };
        }
    }
}
