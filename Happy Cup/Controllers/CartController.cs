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
using Happy_Cup.Security;

namespace Happy_Cup.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly CoffeeGoDbContext _context;
        private readonly IVnPaymentService _vnPaymentService;
        private readonly ILogger<CartController> _logger;
        private const string GuestCartCookieName = "ez_guest_cart_token";

        public CartController(
            ICartService cartService,
            CoffeeGoDbContext context,
            IVnPaymentService vnPaymentService,
            ILogger<CartController> logger)
        {
            _cartService = cartService;
            _context = context;
            _vnPaymentService = vnPaymentService;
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

            if (!await OwnsCartItemAsync(cartItemId)) return NotFound();
            if (delta is not (1 or -1)) return BadRequest(new { success = false, message = "Chỉ được tăng hoặc giảm một sản phẩm mỗi lần." });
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

            if (!await OwnsCartItemAsync(cartItemId)) return NotFound();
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

        public class CheckCouponDto
        {
            public string Code { get; set; } = string.Empty;
        }

        // POST: /Cart/CheckCoupon (AJAX kiểm tra mã giảm giá)
        [HttpPost]
        public async Task<IActionResult> CheckCoupon([FromBody] CheckCouponDto req)
        {
            if (string.IsNullOrWhiteSpace(req?.Code))
            {
                return Json(new { success = false, message = "Vui lòng nhập mã giảm giá." });
            }

            var userId = GetCurrentUserId();
            var guestToken = userId.HasValue ? (Guid?)null : GetOrCreateGuestToken();
            var cart = await _cartService.GetCartAsync(userId, guestToken);

            if (!cart.Items.Any())
            {
                return Json(new { success = false, message = "Giỏ hàng của bạn đang trống." });
            }

            var code = req.Code.Trim().ToUpper();
            var now = DateTime.UtcNow;

            var promo = await _context.Promotions
                .FirstOrDefaultAsync(p => p.Code.ToUpper() == code);

            if (promo == null || !promo.IsActive)
            {
                return Json(new { success = false, message = "Mã giảm giá không tồn tại hoặc đã ngừng áp dụng." });
            }

            if (now < promo.StartAt || now > promo.EndAt)
            {
                return Json(new { success = false, message = "Mã giảm giá này hiện không trong thời gian diễn ra sự kiện." });
            }

            if (promo.UsageLimit.HasValue && promo.UsedCount >= promo.UsageLimit.Value)
            {
                return Json(new { success = false, message = "Mã giảm giá đã hết lượt sử dụng." });
            }

            if (cart.SubTotal < promo.MinOrderAmount)
            {
                return Json(new
                {
                    success = false,
                    message = $"Đơn hàng cần đạt tối thiểu {promo.MinOrderAmount:N0} ₫ để áp dụng mã này (Hiện tại: {cart.SubTotal:N0} ₫)."
                });
            }

            decimal discount = 0;
            if (promo.DiscountType == "PERCENT")
            {
                discount = Math.Round(cart.SubTotal * promo.DiscountValue / 100m, 0);
                if (promo.MaxDiscount.HasValue && discount > promo.MaxDiscount.Value)
                {
                    discount = promo.MaxDiscount.Value;
                }
            }
            else
            {
                discount = Math.Min(promo.DiscountValue, cart.SubTotal);
            }

            return Json(new
            {
                success = true,
                code = promo.Code,
                discountType = promo.DiscountType,
                discountAmount = discount,
                discountFormatted = discount.ToString("#,##0") + " ₫",
                message = $"Áp dụng thành công! Đơn hàng được giảm {discount:N0} ₫"
            });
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

            // Xử lý loại đơn hàng: PICKUP hoặc DELIVERY
            var isPickup = string.Equals(model.OrderType, "PICKUP", StringComparison.OrdinalIgnoreCase);
            var orderType = isPickup ? "PICKUP" : "DELIVERY";
            if (!string.Equals(model.OrderType, "PICKUP", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(model.OrderType, "DELIVERY", StringComparison.OrdinalIgnoreCase))
                ModelState.AddModelError(nameof(model.OrderType), "Hình thức nhận hàng không hợp lệ.");

            if (string.IsNullOrWhiteSpace(model.CustomerName))
            {
                ModelState.AddModelError(nameof(model.CustomerName), "Vui lòng nhập họ và tên người nhận.");
            }
            if (string.IsNullOrWhiteSpace(model.CustomerPhone))
            {
                ModelState.AddModelError(nameof(model.CustomerPhone), "Vui lòng nhập số điện thoại người nhận.");
            }

            if (!isPickup && string.IsNullOrWhiteSpace(model.DeliveryAddress))
            {
                ModelState.AddModelError(nameof(model.DeliveryAddress), "Đơn hàng giao tận nơi (Delivery) cần có địa chỉ chi tiết.");
            }

            // Kiểm tra phương thức thanh toán hợp lệ theo CK_OrderTypeFields
            string paymentMethod = model.PaymentMethod?.Trim().ToUpper() ?? (isPickup ? "CASH_COUNTER" : "COD");
            if (isPickup)
            {
                if (paymentMethod != "CASH_COUNTER" && paymentMethod != "VNPAY")
                {
                    ModelState.AddModelError(nameof(model.PaymentMethod), "Nhận tại quầy chỉ hỗ trợ tiền mặt tại quầy hoặc VNPay.");
                    paymentMethod = "CASH_COUNTER";
                }
            }
            else
            {
                if (paymentMethod != "COD" && paymentMethod != "VNPAY")
                {
                    ModelState.AddModelError(nameof(model.PaymentMethod), "Giao hàng chỉ hỗ trợ COD hoặc VNPay.");
                    paymentMethod = "COD";
                }
            }

            if (!ModelState.IsValid)
            {
                return CheckoutError(cart, model);
            }

            // Xử lý áp dụng mã giảm giá (Promotion) nếu có
            decimal discount = 0;
            int? promotionId = null;
            if (!string.IsNullOrWhiteSpace(model.PromotionCode))
            {
                var cleanCode = model.PromotionCode.Trim().ToUpper();
                var now = DateTime.UtcNow;

                var promo = await _context.Promotions
                    .FirstOrDefaultAsync(p => p.Code.ToUpper() == cleanCode && p.IsActive);

                if (promo != null && now >= promo.StartAt && now <= promo.EndAt)
                {
                    if ((promo.UsageLimit == null || promo.UsedCount < promo.UsageLimit) && cart.SubTotal >= promo.MinOrderAmount)
                    {
                        if (promo.DiscountType == "PERCENT")
                        {
                            discount = Math.Round(cart.SubTotal * promo.DiscountValue / 100m, 0);
                            if (promo.MaxDiscount.HasValue && discount > promo.MaxDiscount.Value)
                            {
                                discount = promo.MaxDiscount.Value;
                            }
                        }
                        else
                        {
                            discount = Math.Min(promo.DiscountValue, cart.SubTotal);
                        }

                        discount = Math.Min(discount, cart.SubTotal);
                        promotionId = promo.PromotionId;
                        promo.UsedCount++;
                    }
                }
            }

            decimal deliveryFee = isPickup ? 0 : cart.ShippingFee;
            if (!string.IsNullOrWhiteSpace(model.PromotionCode) && !promotionId.HasValue)
            {
                ModelState.AddModelError(nameof(model.PromotionCode), "Mã ưu đãi không còn hiệu lực, hết lượt hoặc đơn chưa đủ điều kiện. Vui lòng kiểm tra hoặc xóa mã trước khi đặt.");
                return CheckoutError(cart, model);
            }

            // Bắt đầu Transaction đảm bảo tính toàn vẹn tuyệt đối
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Tạo mã đơn hàng độc nhất
                var orderCode = $"EZ{DateTime.UtcNow:yyMMddHHmmss}{Random.Shared.Next(100, 999)}";

                var order = new Order
                {
                    OrderCode = orderCode,
                    UserId = userId,
                    CustomerName = model.CustomerName.Trim(),
                    CustomerPhone = model.CustomerPhone.Trim(),
                    OrderType = orderType,
                    OrderStatus = "PENDING",
                    DeliveryAddress = isPickup ? null : model.DeliveryAddress?.Trim(),
                    Subtotal = cart.SubTotal,
                    DiscountAmount = discount,
                    DeliveryFee = deliveryFee,
                    PromotionId = promotionId,
                    PaymentMethod = paymentMethod,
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

                // Nếu là đơn DELIVERY thì khởi tạo bản ghi Delivery chờ điều phối
                if (!isPickup)
                {
                    var delivery = new Delivery
                    {
                        OrderId = order.OrderId,
                        DeliveryFee = deliveryFee,
                        DeliveryStatus = "WAITING"
                    };
                    _context.Deliveries.Add(delivery);
                    await _context.SaveChangesAsync();
                }

                // Tính tổng tiền cần thanh toán
                var payableAmount = order.Subtotal - order.DiscountAmount + order.DeliveryFee;
                if (payableAmount < 0) payableAmount = 0;

                // Tạo bản ghi Payment
                var payment = new Payment
                {
                    OrderId = order.OrderId,
                    PaymentMethod = paymentMethod,
                    Amount = payableAmount,
                    Status = "PENDING",
                    CreatedAt = DateTime.UtcNow
                };
                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();

                // Ghi nhận lịch sử trạng thái khởi tạo
                string note;
                if (isPickup)
                {
                    note = paymentMethod == "VNPAY"
                        ? "Khách hàng đặt đơn Take Away (ASAP), thanh toán trực tuyến qua VNPay"
                        : "Khách hàng đặt đơn Take Away (ASAP), thanh toán tiền mặt tại quầy";
                }
                else
                {
                    note = paymentMethod == "VNPAY"
                        ? "Khách hàng đặt đơn Delivery, thanh toán trực tuyến qua VNPay"
                        : "Khách hàng đặt đơn Delivery, thanh toán tiền mặt khi nhận hàng (COD)";
                }

                var history = new OrderStatusHistory
                {
                    OrderId = order.OrderId,
                    OldStatus = null,
                    NewStatus = "PENDING",
                    ChangedByUserId = userId,
                    Note = note,
                    ChangedAt = DateTime.UtcNow
                };
                _context.OrderStatusHistories.Add(history);
                await _context.SaveChangesAsync();

                // Xóa giỏ hàng
                await _cartService.ClearCartAsync(userId, guestToken);

                // Commit toàn bộ Transaction
                await transaction.CommitAsync();
                if (!userId.HasValue) OrderAccess.RememberGuestOrder(HttpContext, order.OrderId);

                // Nếu chọn thanh toán VNPay -> Chuyển hướng tới cổng thanh toán VNPay
                if (paymentMethod == "VNPAY")
                {
                    var vnpayUrl = _vnPaymentService.CreatePaymentUrl(
                        HttpContext,
                        order,
                        payableAmount,
                        $"Thanh toan don hang {order.OrderCode}");

                    return Redirect(vnpayUrl);
                }

                // Nếu chọn COD hoặc CASH_COUNTER -> Chuyển hướng tới trang thông báo thành công
                return RedirectToAction(nameof(OrderSuccess), new { orderCode = order.OrderCode });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Lỗi xảy ra trong quá trình đặt hàng: {Message}", ex.Message);
                TempData["Error"] = "Đã có lỗi xảy ra trong quá trình xử lý đơn hàng: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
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

            if (!OrderAccess.CanRead(HttpContext, order)) return NotFound();
            return View(order);
        }

        private Task<bool> OwnsCartItemAsync(int cartItemId)
        {
            var userId = GetCurrentUserId();
            Guid? guestToken = null;
            if (!userId.HasValue && Request.Cookies.TryGetValue(GuestCartCookieName, out var value)
                && Guid.TryParse(value, out var token)) guestToken = token;
            if (!userId.HasValue && !guestToken.HasValue) return Task.FromResult(false);
            return _context.CartItems.AnyAsync(item => item.CartItemId == cartItemId &&
                (userId.HasValue ? item.Cart.UserId == userId :
                    item.Cart.UserId == null && item.Cart.GuestToken == guestToken));
        }

        private IActionResult CheckoutError(CartDto cart, CheckoutViewModel model)
        {
            ViewBag.CustomerName = model.CustomerName;
            ViewBag.CustomerPhone = model.CustomerPhone;
            ViewBag.DeliveryAddress = model.DeliveryAddress;
            ViewBag.CheckoutForm = model;
            return View("Checkout", cart);
        }
    }
}
