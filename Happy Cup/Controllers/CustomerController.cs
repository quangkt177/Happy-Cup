using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using Repositories;
using Services.ViewModels;
using System.Security.Claims;

namespace Happy_Cup.Controllers
{
    [Authorize(Roles = "CUSTOMER")]
    public class CustomerController : Controller
    {
        private readonly CoffeeGoDbContext _context;
        private readonly PasswordHasher<User> _hasher;

        public CustomerController(CoffeeGoDbContext context)
        {
            _context = context;
            _hasher = new PasswordHasher<User>();
        }

        private int GetUserId()
        {
            return int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );
        }

        // =====================================
        // 1. PERSONAL INFORMATION
        // =====================================

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            int userId = GetUserId();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                return NotFound();

            var model = new ProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            int userId = GetUserId();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                return NotFound();

            string email = model.Email.Trim().ToLower();

            bool emailExists = await _context.Users.AnyAsync(
                u => u.Email == email && u.UserId != userId
            );

            if (emailExists)
            {
                ModelState.AddModelError("Email", "Email đã được sử dụng");
                return View(model);
            }

            if (!string.IsNullOrWhiteSpace(model.Phone))
            {
                bool phoneExists = await _context.Users.AnyAsync(
                    u => u.Phone == model.Phone && u.UserId != userId
                );

                if (phoneExists)
                {
                    ModelState.AddModelError("Phone", "Số điện thoại đã được sử dụng");
                    return View(model);
                }
            }

            user.FullName = model.FullName.Trim();
            user.Email = email;
            user.Phone = model.Phone;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật thông tin thành công";

            return RedirectToAction(nameof(Profile));
        }

        // =====================================
        // 2. CUSTOMER ADDRESSES
        // =====================================

        [HttpGet]
        public async Task<IActionResult> Addresses()
        {
            int userId = GetUserId();

            var addresses = await _context.CustomerAddresses
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.IsDefault)
                .ToListAsync();

            return View(addresses);
        }

        [HttpGet]
        public IActionResult AddAddress()
        {
            return View(new AddressViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAddress(AddressViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            int userId = GetUserId();

            bool hasAddress = await _context.CustomerAddresses
                .AnyAsync(a => a.UserId == userId);

            if (model.IsDefault || !hasAddress)
            {
                var oldAddresses = await _context.CustomerAddresses
                    .Where(a => a.UserId == userId)
                    .ToListAsync();

                foreach (var address in oldAddresses)
                    address.IsDefault = false;
            }

            var newAddress = new CustomerAddress
            {
                UserId = userId,
                RecipientName = model.RecipientName.Trim(),
                Phone = model.Phone.Trim(),
                AddressLine = model.AddressLine.Trim(),
                Ward = model.Ward,
                City = model.City.Trim(),
                IsDefault = model.IsDefault || !hasAddress
            };

            _context.CustomerAddresses.Add(newAddress);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm địa chỉ thành công";

            return RedirectToAction(nameof(Addresses));
        }

        [HttpGet]
        public async Task<IActionResult> EditAddress(int id)
        {
            int userId = GetUserId();

            var address = await _context.CustomerAddresses
                .FirstOrDefaultAsync(a =>
                    a.AddressId == id && a.UserId == userId);

            if (address == null)
                return NotFound();

            var model = new AddressViewModel
            {
                AddressId = address.AddressId,
                RecipientName = address.RecipientName,
                Phone = address.Phone,
                AddressLine = address.AddressLine,
                Ward = address.Ward,
                City = address.City,
                IsDefault = address.IsDefault
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAddress(AddressViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            int userId = GetUserId();

            var address = await _context.CustomerAddresses
                .FirstOrDefaultAsync(a =>
                    a.AddressId == model.AddressId &&
                    a.UserId == userId);

            if (address == null)
                return NotFound();

            if (model.IsDefault)
            {
                var oldAddresses = await _context.CustomerAddresses
                    .Where(a => a.UserId == userId)
                    .ToListAsync();

                foreach (var item in oldAddresses)
                    item.IsDefault = false;
            }

            address.RecipientName = model.RecipientName.Trim();
            address.Phone = model.Phone.Trim();
            address.AddressLine = model.AddressLine.Trim();
            address.Ward = model.Ward;
            address.City = model.City.Trim();
            address.IsDefault = model.IsDefault;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật địa chỉ thành công";

            return RedirectToAction(nameof(Addresses));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            int userId = GetUserId();

            var address = await _context.CustomerAddresses
                .FirstOrDefaultAsync(a =>
                    a.AddressId == id && a.UserId == userId);

            if (address == null)
                return NotFound();

            _context.CustomerAddresses.Remove(address);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Xóa địa chỉ thành công";

            return RedirectToAction(nameof(Addresses));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetDefaultAddress(int id)
        {
            int userId = GetUserId();

            var addresses = await _context.CustomerAddresses
                .Where(a => a.UserId == userId)
                .ToListAsync();

            var selected = addresses.FirstOrDefault(
                a => a.AddressId == id
            );

            if (selected == null)
                return NotFound();

            foreach (var address in addresses)
                address.IsDefault = address.AddressId == id;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Addresses));
        }

        // =====================================
        // 3. CHANGE PASSWORD
        // =====================================

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            int userId = GetUserId();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                return NotFound();

            var result = _hasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                model.CurrentPassword
            );

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    "CurrentPassword",
                    "Mật khẩu hiện tại không chính xác"
                );

                return View(model);
            }

            user.PasswordHash = _hasher.HashPassword(
                user,
                model.NewPassword
            );

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đổi mật khẩu thành công";

            return RedirectToAction(nameof(Profile));
        }

        // =====================================
        // 4. ORDER HISTORY & DETAILS
        // =====================================

        [HttpGet]
        public async Task<IActionResult> Orders()
        {
            int userId = GetUserId();

            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Review)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> OrderDetails(int id)
        {
            int userId = GetUserId();

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.OrderItemToppings)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Review)
                .Include(o => o.Payments)
                    .ThenInclude(p => p.PaymentTransactions)
                .Include(o => o.OrderStatusHistories)
                .Include(o => o.Delivery)
                .FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // =====================================
        // 5. PRODUCT REVIEW
        // =====================================

        [HttpGet]
        public async Task<IActionResult> Review(int orderItemId)
        {
            int userId = GetUserId();

            var orderItem = await _context.OrderItems
                .Include(i => i.Order)
                .Include(i => i.Review)
                .FirstOrDefaultAsync(i =>
                    i.OrderItemId == orderItemId &&
                    i.Order.UserId == userId);

            if (orderItem == null)
                return NotFound();

            if (orderItem.Order.OrderStatus != "COMPLETED")
            {
                TempData["Error"] = "Chỉ được đánh giá đơn hàng đã hoàn thành";
                return RedirectToAction(nameof(Orders));
            }

            if (orderItem.Review != null)
            {
                TempData["Error"] = "Sản phẩm đã được đánh giá";
                return RedirectToAction(nameof(Orders));
            }

            ViewBag.ProductName = orderItem.ProductName;

            return View(new ReviewViewModel
            {
                OrderItemId = orderItemId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Review(ReviewViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var itemName = await _context.OrderItems
                    .Where(i => i.OrderItemId == model.OrderItemId)
                    .Select(i => i.ProductName)
                    .FirstOrDefaultAsync();

                ViewBag.ProductName = itemName;
                return View(model);
            }

            int userId = GetUserId();

            var orderItem = await _context.OrderItems
                .Include(i => i.Order)
                .FirstOrDefaultAsync(i =>
                    i.OrderItemId == model.OrderItemId &&
                    i.Order.UserId == userId);

            if (orderItem == null)
                return NotFound();

            if (orderItem.Order.OrderStatus != "COMPLETED")
            {
                TempData["Error"] = "Đơn hàng chưa hoàn thành";
                return RedirectToAction(nameof(Orders));
            }

            bool alreadyReviewed = await _context.Reviews
                .AnyAsync(r => r.OrderItemId == model.OrderItemId);

            if (alreadyReviewed)
            {
                TempData["Error"] = "Sản phẩm đã được đánh giá";
                return RedirectToAction(nameof(Orders));
            }

            var review = new Review
            {
                OrderItemId = model.OrderItemId,
                UserId = userId,
                Rating = model.Rating,
                Comment = model.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đánh giá sản phẩm thành công";

            return RedirectToAction(nameof(Orders));
        }
    }
}