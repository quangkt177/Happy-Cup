using System.Collections.Generic;
using System.Threading.Tasks;
using Models;
using Models.DTO;

namespace Services
{
    public interface IProductService
    {
        Task<List<Category>> GetCategoriesAsync();
        Task<List<Product>> GetFeaturedProductsAsync(int count = 12);
        Task<List<Product>> GetProductsAsync(int? categoryId = null, string? search = null, string? sort = null, string? priceRange = null);
        Task<int> GetProductCountAsync(string? search = null, string? priceRange = null);
        Task<ProductDetailViewModel?> GetProductDetailsAsync(int id);
    }
}
