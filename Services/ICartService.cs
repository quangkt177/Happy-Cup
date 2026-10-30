using System;
using System.Threading.Tasks;
using Models;
using Models.DTO;

namespace Services
{
    public interface ICartService
    {
        Task<Cart> GetOrCreateCartAsync(int? userId, Guid? guestToken);
        Task<CartDto> GetCartAsync(int? userId, Guid? guestToken);
        Task<int> GetCartItemCountAsync(int? userId, Guid? guestToken);
        Task<bool> AddToCartAsync(int? userId, Guid? guestToken, AddToCartDto dto);
        Task<bool> UpdateQuantityAsync(int cartItemId, int delta);
        Task<bool> RemoveItemAsync(int cartItemId);
        Task<bool> ClearCartAsync(int? userId, Guid? guestToken);
    }
}
