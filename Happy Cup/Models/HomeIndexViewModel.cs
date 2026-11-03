using Models;

namespace Happy_Cup.Models
{
    public class HomeIndexViewModel
    {
        public List<Category> Categories { get; set; } = new();
        public List<Product> Products { get; set; } = new();
        public List<Promotion> Promotions { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
        public string? SelectedCategoryName { get; set; }
        public string? SearchKeyword { get; set; }
        public string? Sort { get; set; }
        public string? PriceRange { get; set; }
        public int TotalProductsCount { get; set; }
    }
}
