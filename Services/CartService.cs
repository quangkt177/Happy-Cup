using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Models;
using Models.DTO;
using Repositories;

namespace Services
{
    public class CartService : ICartService
    {
        private readonly CoffeeGoDbContext _context;

        public CartService(CoffeeGoDbContext context)
        {
            _context = context;
        }

        private static byte NormalizeLevel(byte val)
        {
            if (val <= 12) return 0;
            if (val <= 37) return 25;
            if (val <= 62) return 50;
            if (val <= 87) return 75;
            return 100;
        }

        public async Task<Cart> GetOrCreateCartAsync(int? userId, Guid? guestToken)
        {
            Cart? cart = null;

            if (userId.HasValue && userId.Value > 0)
            {
                cart = await _context.Carts
                    .Include(c => c.CartItems)
                    .FirstOrDefaultAsync(c => c.UserId == userId.Value);

                if (cart == null)
                {
                    cart = new Cart
                    {
                        UserId = userId.Value,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Carts.Add(cart);
                    await _context.SaveChangesAsync();
                }
            }
            else if (guestToken.HasValue)
            {
                cart = await _context.Carts
                    .Include(c => c.CartItems)
                    .FirstOrDefaultAsync(c => c.GuestToken == guestToken.Value);

                if (cart == null)
                {
                    cart = new Cart
                    {
                        GuestToken = guestToken.Value,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Carts.Add(cart);
                    await _context.SaveChangesAsync();
                }
            }
            else
            {
                var newGuest = Guid.NewGuid();
                cart = new Cart
                {
                    GuestToken = newGuest,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        public async Task<CartDto> GetCartAsync(int? userId, Guid? guestToken)
        {
            var cart = await GetCartEntityAsync(userId, guestToken);
            if (cart == null)
            {
                return new CartDto
                {
                    UserId = userId,
                    GuestToken = guestToken
                };
            }

            var result = new CartDto
            {
                CartId = cart.CartId,
                UserId = cart.UserId,
                GuestToken = cart.GuestToken,
                Items = cart.CartItems.Select(ci => new CartItemDto
                {
                    CartItemId = ci.CartItemId,
                    VariantId = ci.VariantId,
                    ProductId = ci.Variant?.ProductId ?? 0,
                    ProductName = ci.Variant?.Product?.ProductName ?? "Sản phẩm",
                    ImageUrl = ci.Variant?.Product?.ImageUrl,
                    CategoryName = ci.Variant?.Product?.Category?.CategoryName ?? "",
                    SizeCode = ci.Variant?.SizeCode ?? "M",
                    VariantPrice = ci.Variant?.Price ?? 0,
                    SugarLevel = ci.SugarLevel,
                    IceLevel = ci.IceLevel,
                    Note = ci.Note,
                    Quantity = ci.Quantity,
                    Toppings = ci.CartItemToppings.Select(cit => new CartItemToppingDto
                    {
                        ToppingId = cit.ToppingId,
                        ToppingName = cit.Topping?.ToppingName ?? "Topping",
                        Price = cit.Topping?.Price ?? 0,
                        Quantity = cit.Quantity
                    }).ToList()
                }).ToList()
            };

            return result;
        }

        public async Task<int> GetCartItemCountAsync(int? userId, Guid? guestToken)
        {
            IQueryable<Cart> query = _context.Carts;
            if (userId.HasValue && userId.Value > 0)
            {
                query = query.Where(c => c.UserId == userId.Value);
            }
            else if (guestToken.HasValue)
            {
                query = query.Where(c => c.GuestToken == guestToken.Value);
            }
            else
            {
                return 0;
            }

            var cart = await query
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync();

            return cart?.CartItems.Sum(i => i.Quantity) ?? 0;
        }

        public async Task<bool> AddToCartAsync(int? userId, Guid? guestToken, AddToCartDto dto)
        {
            var cart = await GetOrCreateCartAsync(userId, guestToken);

            var variant = await _context.ProductVariants
                .Where(v => _context.Products.Where(CoffeeCatalog.Products)
                    .Any(p => p.ProductId == v.ProductId))
                .FirstOrDefaultAsync(v => v.VariantId == dto.VariantId && v.IsAvailable);

            if (variant == null)
            {
                return false;
            }

            dto.SugarLevel = NormalizeLevel(dto.SugarLevel);
            dto.IceLevel = NormalizeLevel(dto.IceLevel);

            // Tải danh sách item hiện có kèm toppings để so khớp món trùng
            var existingItems = await _context.CartItems
                .Include(ci => ci.CartItemToppings)
                .Where(ci => ci.CartId == cart.CartId && ci.VariantId == dto.VariantId)
                .ToListAsync();

            var normalizedToppings = (dto.ToppingIds ?? new List<int>())
                .Distinct()
                .OrderBy(t => t)
                .ToList();

            var normalizedNote = (dto.Note ?? string.Empty).Trim();

            CartItem? matchedItem = null;
            foreach (var item in existingItems)
            {
                if (item.SugarLevel == dto.SugarLevel &&
                    item.IceLevel == dto.IceLevel &&
                    (item.Note ?? string.Empty).Trim() == normalizedNote)
                {
                    var itemToppings = item.CartItemToppings
                        .Select(t => t.ToppingId)
                        .OrderBy(t => t)
                        .ToList();

                    if (itemToppings.SequenceEqual(normalizedToppings))
                    {
                        matchedItem = item;
                        break;
                    }
                }
            }

            if (matchedItem != null)
            {
                matchedItem.Quantity = Math.Min(100, matchedItem.Quantity + Math.Clamp(dto.Quantity, 1, 100));
            }
            else
            {
                var newItem = new CartItem
                {
                    CartId = cart.CartId,
                    VariantId = dto.VariantId,
                    Quantity = Math.Max(1, Math.Min(100, dto.Quantity)),
                    SugarLevel = dto.SugarLevel,
                    IceLevel = dto.IceLevel,
                    Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim()
                };

                _context.CartItems.Add(newItem);
                await _context.SaveChangesAsync();

                if (normalizedToppings.Any())
                {
                    foreach (var topId in normalizedToppings)
                    {
                        _context.CartItemToppings.Add(new CartItemTopping
                        {
                            CartItemId = newItem.CartItemId,
                            ToppingId = topId,
                            Quantity = 1
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateQuantityAsync(int cartItemId, int delta)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.CartItemToppings)
                .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId);

            if (cartItem == null)
            {
                return false;
            }

            if (delta is not (1 or -1) || cartItem.Quantity + delta > 100) return false;
            cartItem.Quantity += delta;
            if (cartItem.Quantity <= 0)
            {
                if (cartItem.CartItemToppings.Any())
                {
                    _context.CartItemToppings.RemoveRange(cartItem.CartItemToppings);
                }
                _context.CartItems.Remove(cartItem);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveItemAsync(int cartItemId)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.CartItemToppings)
                .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId);

            if (cartItem == null)
            {
                return false;
            }

            if (cartItem.CartItemToppings.Any())
            {
                _context.CartItemToppings.RemoveRange(cartItem.CartItemToppings);
            }
            _context.CartItems.Remove(cartItem);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ClearCartAsync(int? userId, Guid? guestToken)
        {
            var cart = await GetCartEntityAsync(userId, guestToken);
            if (cart == null) return false;

            var items = await _context.CartItems
                .Include(ci => ci.CartItemToppings)
                .Where(ci => ci.CartId == cart.CartId)
                .ToListAsync();

            foreach (var item in items)
            {
                if (item.CartItemToppings.Any())
                {
                    _context.CartItemToppings.RemoveRange(item.CartItemToppings);
                }
                _context.CartItems.Remove(item);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<Cart?> GetCartEntityAsync(int? userId, Guid? guestToken)
        {
            IQueryable<Cart> query = _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Variant)
                        .ThenInclude(v => v.Product)
                            .ThenInclude(p => p.Category)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.CartItemToppings)
                        .ThenInclude(cit => cit.Topping);

            if (userId.HasValue && userId.Value > 0)
            {
                return await query.FirstOrDefaultAsync(c => c.UserId == userId.Value);
            }

            if (guestToken.HasValue)
            {
                return await query.FirstOrDefaultAsync(c => c.GuestToken == guestToken.Value);
            }

            return null;
        }
    }
}
