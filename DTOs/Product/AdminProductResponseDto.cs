namespace FitStyle.DTOs.Product
{
    public class AdminProductResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public string Category { get; set; }
        public string Gender { get; set; }
        public bool IsActive { get; set; }
        public List<VariantResponseDto> Variants { get; set; } = new();
    }
}
