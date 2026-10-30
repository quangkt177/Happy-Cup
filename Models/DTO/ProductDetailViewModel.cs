using System.Collections.Generic;

namespace Models.DTO
{
    public class ProductDetailViewModel
    {
        public Product Product { get; set; } = null!;
        public List<ProductVariant> Variants { get; set; } = new();
        public List<Topping> AvailableToppings { get; set; } = new();
        public List<Product> RelatedProducts { get; set; } = new();
    }
}
