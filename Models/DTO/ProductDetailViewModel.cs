using System.Collections.Generic;
using System.Linq;

namespace Models.DTO
{
    public class ProductDetailViewModel
    {
        public Product Product { get; set; } = null!;
        public List<ProductVariant> Variants { get; set; } = new();
        public List<Topping> AvailableToppings { get; set; } = new();
        public List<Product> RelatedProducts { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
        public double AverageRating => Reviews.Count == 0 ? 0 : Reviews.Average(r => r.Rating);
    }
}
