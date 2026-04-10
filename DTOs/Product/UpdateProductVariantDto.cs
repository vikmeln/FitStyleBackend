namespace FitStyle.DTOs.Product
{
    public class UpdateProductVariantDto
    {
        public int? Id { get; set; }
        public string? Size { get; set; }
        public string? Color { get; set; }
        public decimal? Price { get; set; }
        public int? Stock { get; set; }
        public bool? IsActive { get; set; }
    }
}
