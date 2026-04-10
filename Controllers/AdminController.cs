using FitStyle.DTOs.Order;
using FitStyle.DTOs.Product;
using FitStyle.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitStyle.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IAdminLogService _logService;
        private readonly IOrderService _orderService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ICategoryService _categoryService;
        public AdminController(IProductService productService, IAdminLogService logService, IOrderService orderService, UserManager<IdentityUser> userManager, ICategoryService categoryService)
        {
            _productService = productService;
            _logService = logService;
            _orderService = orderService;
            _userManager = userManager;
            _categoryService = categoryService;
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var users = await _userManager.Users
                .Select(u => new
                {
                    u.Id,
                    u.Email
                })
                .ToListAsync();
            await _logService.LogAsync(
                adminId,
                "ViewUsers",
                "User",
                0,
                "Просмотрен список пользователей"
            );
            return Ok(users);
        }

        [HttpPost("products")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            var result = await _productService.CreateAsync(dto);
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            await _logService.LogAsync(
                adminId,
                "CreateProduct",
                "Product",
                result.Id,
                $"Создан товар {result.Name}"
            );
            return CreatedAtAction(nameof(GetProductById), new { id = result.Id }, result);
        }

        [HttpPut("products/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            var result = await _productService.UpdateAsync(id, dto);
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            await _logService.LogAsync(
                adminId,
                "UpdateProduct",
                "Product",
                id,
                $"Обновлён товар {result.Name}"
            );
            return Ok(result);
        }

        [HttpDelete("products/{id}")]
        public async Task<IActionResult> DeactivateProduct(int id)
        {
            await _productService.DeactivateAsync(id);
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            await _logService.LogAsync(
                adminId,
                "DeactivateProduct",
                "Product",
                id,
                $"Деактивирован товар с ID {id}"
            );
            return NoContent();
        }

        [HttpPatch("products/{id}/activate")]
        public async Task<IActionResult> ActivateProduct(int id)
        {
            await _productService.ActivateAsync(id);
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            await _logService.LogAsync(
                adminId,
                "ActivateProduct",
                "Product",
                id,
                $"Активирован товар с ID {id}"
            );
            return NoContent();
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetAllProducts([FromQuery] AdminProductQueryParameters parameters)
        {
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var result = await _productService.GetActiveAsync(parameters, true);
            await _logService.LogAsync(
                adminId,
                "ViewProductsPaged",
                "Product",
                0,
                $"Просмотр страницы {parameters.Page} товаров"
            );
            return Ok(result);
        }

        [HttpGet("products/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetByIdForAdminAsync(id);
            return Ok(product);
        }

        [HttpPatch("orders/{id}/status")]
        public async Task<IActionResult> ChangeOrderStatus(int id, [FromBody] ChangeOrderStatusDto dto)
        {
            await _orderService.ChangeStatusAsync(id, dto.Status);
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            await _logService.LogAsync(
                adminId,
                "ChangeOrderStatus",
                "Order",
                id,
                $"Изменён статус заказа на {dto.Status}"
            );
            return NoContent();
        }

        [HttpGet("orders/{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var order = await _orderService.GetOrderByIdAsync(id, adminId, true);
            await _logService.LogAsync(
                adminId,
                "ViewOrder",
                "Order",
                id,
                $"Просмотрен заказ ID {id}"
            );
            return Ok(order);
        }

        [HttpGet("orders")]
        public async Task<IActionResult> GetAllOrders()
        {
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var orders = await _orderService.GetAllOrdersAsync();
            await _logService.LogAsync(
                adminId,
                "ViewAllOrders",
                "Order",
                0,
                "Просмотрен список всех заказов"
            );
            return Ok(orders);
        }

        [HttpPost("categories")]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
        {
            var category = await _categoryService.CreateAsync(dto.Name);
            return Ok(category);
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _categoryService.GetAllAsync();
            return Ok(categories);
        }
    }
}