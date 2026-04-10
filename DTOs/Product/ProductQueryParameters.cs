using FitStyle.Models;

namespace FitStyle.DTOs.Product
{
    public class ProductQueryParameters
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Search { get; set; }
        public string? Category { get; set; }
        public Gender? Gender { get; set; }
        public string? Size { get; set; }
        public string? Color { get; set; }
    }
}
