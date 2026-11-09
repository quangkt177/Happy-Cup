using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Models;
using Models.DTO;
using Repositories;
using Services;

namespace Happy_Cup.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly CoffeeGoDbContext _context;
        private readonly ILogger<CartController> _logger;
        private const string GuestCartCookieName = "ez_guest_cart_token";

        public CartController(
            ICartService cartService,
            CoffeeGoDbContext context,
            ILogger<CartController> logger)
        {
            _cartService = cartService;
            _context = context;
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

            if (userId.HasValue)
            {
                var user = await _context.Users
                    .Include(u => u.CustomerAddresses)
                    .FirstOrDefaultAsync(u => u.UserId == userId.Value);

                if (user != null)
                {
                    var defaultAddr = user.CustomerAddresses?.FirstOrDefault(a => a.IsDefault)
                                      ?? user.CustomerAddresses?.FirstOrDefault();

                    ViewBag.CustomerName = defaultAddr?.RecipientName ?? user.FullName;
                    ViewBag.CustomerPhone = defaultAddr?.Phone ?? user.Phone;
                    ViewBag.DeliveryAddress = defaultAddr?.AddressLine;
                }
            }

            return View(cart);
        }

        // POST: /Cart/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder([FromForm] CheckoutViewModel model)
        {
            var userId = GetCurrentUserId();
            var guestToken = userId.HasValue ? (Guid?)null : GetOrCreateGuestToken();
            var cart = await _cartService.GetCartAsync(userId, guestToken);

            if (!cart.Items.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống. Vui lòng chọn món trước khi đặt.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(model.CustomerName))
            {
                ModelState.AddModelError(nameof(model.CustomerName), "Vui lòng nhập họ và tên người nhận.");
            }
            if (string.IsNullOrWhiteSpace(model.CustomerPhone))
            {
                ModelState.AddModelError(nameof(model.CustomerPhone), "Vui lòng nhập số điện thoại người nhận.");
            }
            if (string.IsNullOrWhiteSpace(model.DeliveryAddress))
            {
                ModelState.AddModelError(nameof(model.DeliveryAddress), "Vui lòng nhập địa chỉ giao hàng chi tiết.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.CustomerName = model.CustomerName;
                ViewBag.CustomerPhone = model.CustomerPhone;
                ViewBag.DeliveryAddress = model.DeliveryAddress;
                return View("Checkout", cart);
            }

            // Tạo mã đơn hàng độc nhất
            var orderCode = $"EZ{DateTime.UtcNow:yyMMddHHmmss}{Random.Shared.Next(100, 999)}";

            var order = new Order
            {
                OrderCode = orderCode,
                UserId = userId,
                CustomerName = model.CustomerName.Trim(),
                CustomerPhone = model.CustomerPhone.Trim(),
                OrderType = "DELIVERY",
                OrderStatus = "PENDING",
                DeliveryAddress = model.DeliveryAddress.Trim(),
                Subtotal = cart.SubTotal,
                DiscountAmount = 0,
                DeliveryFee = cart.ShippingFee,
                PaymentMethod = "COD",
                PaymentStatus = "UNPAID",
                CustomerNote = string.IsNullOrWhiteSpace(model.CustomerNote) ? null : model.CustomerNote.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Thêm các món trong đơn hàng
            foreach (var item in cart.Items)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId > 0 ? item.ProductId : null,
                    VariantId = item.VariantId > 0 ? item.VariantId : null,
                    ProductName = item.ProductName,
                    SizeCode = item.SizeCode,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    SugarLevel = item.SugarLevel,
                    IceLevel = item.IceLevel,
                    Note = item.Note
                };

                _context.OrderItems.Add(orderItem);
                await _context.SaveChangesAsync();

                if (item.Toppings != null && item.Toppings.Any())
                {
                    foreach (var top in item.Toppings)
                    {
                        var toppingItem = new OrderItemTopping
                        {
                            OrderItemId = orderItem.OrderItemId,
                            ToppingId = top.ToppingId > 0 ? top.ToppingId : null,
                            ToppingName = top.ToppingName,
                            UnitPrice = top.Price,
                            Quantity = top.Quantity
                        };
                        _context.OrderItemToppings.Add(toppingItem);
                    }
                    await _context.SaveChangesAsync();
                }
            }

            // Tạo bản ghi Payment COD trạng thái PENDING để thuận theo luồng Staff & Shipper thu tiền
            var payment = new Payment
            {
                OrderId = order.OrderId,
                PaymentMethod = "COD",
                Amount = cart.TotalAmount,
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow
            };
            _context.Payments.Add(payment);

            // Ghi nhận lịch sử trạng thái ban đầu của đơn
            var history = new OrderStatusHistory
            {
                OrderId = order.OrderId,
                OldStatus = null,
                NewStatus = "PENDING",
                ChangedByUserId = userId,
                Note = "Khách hàng đặt đơn Delivery thanh toán tiền mặt khi nhận hàng (COD)",
                ChangedAt = DateTime.UtcNow
            };
            _context.OrderStatusHistories.Add(history);

            await _context.SaveChangesAsync();

            // Xóa sạch giỏ hàng sau khi đặt thành công
            await _cartService.ClearCartAsync(userId, guestToken);

            return RedirectToAction(nameof(OrderSuccess), new { orderCode = order.OrderCode });
        }

        // GET: /Cart/OrderSuccess
        public async Task<IActionResult> OrderSuccess(string orderCode)
        {
            if (string.IsNullOrEmpty(orderCode))
            {
                return RedirectToAction(nameof(Index));
            }

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.OrderItemToppings)
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

            if (order == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(order);
        }
    }
}
