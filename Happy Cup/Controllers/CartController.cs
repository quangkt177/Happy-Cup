using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Models.DTO;
using Services;

namespace Happy_Cup.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly ILogger<CartController> _logger;
        private const string GuestCartCookieName = "ez_guest_cart_token";

        public CartController(ICartService cartService, ILogger<CartController> logger)
        {
            _cartService = cartService;
            _logger = logger;
        }

        private Guid GetOrCreateGuestToken()
        {
            if (Request.Cookies.TryGetValue(GuestCartCookieName, out var tokenStr) && Guid.TryParse(tokenStr, out var token))
            {
                return token;
            }

            var newToken = Guid.NewGuid();
            Response.Cookies.Append(GuestCartCookieName, newToken.ToString(), new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax
            });
            return newToken;
        }

        private int? GetCurrentUserId()
        {
            var userIdStr = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out var userId))
            {
                return userId;
            }
            return null;
        }

        // GET: /Cart
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var guestToken = userId.HasValue ? (Guid?)null : GetOrCreateGuestToken();

            var cart = await _cartService.GetCartAsync(userId, guestToken);
            return View(cart);
        }

        // POST: /Cart/AddToCart (AJAX JSON)
        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            if (dto == null || dto.VariantId <= 0)
            {
                return BadRequest(new { success = false, message = "Dữ liệu sản phẩm không hợp lệ." });
            }

            var userId = GetCurrentUserId();
            var guestToken = userId.HasValue ? (Guid?)null : GetOrCreateGuestToken();

            var success = await _cartService.AddToCartAsync(userId, guestToken, dto);
            var totalCount = await _cartService.GetCartItemCountAsync(userId, guestToken);

            if (success)
            {
                return Json(new { success = true, message = "Đã thêm sản phẩm vào giỏ hàng!", cartCount = totalCount });
            }
            return BadRequest(new { success = false, message = "Không thể thêm sản phẩm vào giỏ hàng." });
        }

        // POST: /Cart/AddToCartForm (Form POST Fallback)
        [HttpPost]
        public async Task<IActionResult> AddToCartForm([FromForm] AddToCartDto dto)
        {
            if (dto != null && dto.VariantId > 0)
            {
                var userId = GetCurrentUserId();
                var guestToken = userId.HasValue ? (Guid?)null : GetOrCreateGuestToken();
                await _cartService.AddToCartAsync(userId, guestToken, dto);
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/UpdateQuantity
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity([FromForm] int cartItemId, [FromForm] int delta)
        {
            if (cartItemId <= 0)
            {
                return BadRequest(new { success = false, message = "Mã sản phẩm trong giỏ không hợp lệ." });
            }

            var success = await _cartService.UpdateQuantityAsync(cartItemId, delta);

            var userId = GetCurrentUserId();
            var guestToken = userId.HasValue ? (Guid?)null : GetOrCreateGuestToken();
            var cart = await _cartService.GetCartAsync(userId, guestToken);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new
                {
                    success,
                    totalItems = cart.TotalItems,
                    subTotal = cart.SubTotal,
                    shippingFee = cart.ShippingFee,
                    totalAmount = cart.TotalAmount
                });
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/RemoveItem
        [HttpPost]
        public async Task<IActionResult> RemoveItem([FromForm] int cartItemId)
        {
            if (cartItemId <= 0)
            {
                return BadRequest(new { success = false, message = "Mã sản phẩm trong giỏ không hợp lệ." });
            }

            var success = await _cartService.RemoveItemAsync(cartItemId);

            var userId = GetCurrentUserId();
            var guestToken = userId.HasValue ? (Guid?)null : GetOrCreateGuestToken();
            var cart = await _cartService.GetCartAsync(userId, guestToken);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new
                {
                    success,
                    totalItems = cart.TotalItems,
                    subTotal = cart.SubTotal,
                    shippingFee = cart.ShippingFee,
                    totalAmount = cart.TotalAmount
                });
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Cart/Count (Dùng cho Badge Header)
        [HttpGet]
        public async Task<IActionResult> Count()
        {
            var userId = GetCurrentUserId();
            Guid? guestToken = null;

            if (Request.Cookies.TryGetValue(GuestCartCookieName, out var tokenStr) && Guid.TryParse(tokenStr, out var token))
            {
                guestToken = token;
            }

            var count = await _cartService.GetCartItemCountAsync(userId, guestToken);
            return Json(new { count });
        }

        // GET: /Cart/Checkout (Chuyển tiếp sang bước Checkout)
        public async Task<IActionResult> Checkout()
        {
            var userId = GetCurrentUserId();
            var guestToken = userId.HasValue ? (Guid?)null : GetOrCreateGuestToken();
            var cart = await _cartService.GetCartAsync(userId, guestToken);

            if (!cart.Items.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            return View(cart);
        }
    }
}
