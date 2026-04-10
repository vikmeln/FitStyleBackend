namespace FitStyle.DTOs.Order
{
    public class OrderItemResponseDto
    {
        public int ProductVariantId { get; set; }
        public decimal PriceAtPurchase { get; set; }
        public int Quantity { get; set; }
    }
}
