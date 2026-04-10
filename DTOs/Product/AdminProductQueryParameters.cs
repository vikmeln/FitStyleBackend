namespace FitStyle.DTOs.Product
{
    public class AdminProductQueryParameters : ProductQueryParameters
    {
        public bool IncludeInactive { get; set; } = true;
    }
}
