using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace Happy_Cup.Controllers
{
    [Authorize(Roles = "SHIPPER")]
    public class ShipperController : Controller
    {
        private readonly IShipperService _service;

        public ShipperController(IShipperService service)
        {
            _service = service;
        }

        // Kiểm tra tài khoản Shipper
        private int? GetShipperId()
        {
            // Kiểm tra đã đăng nhập
            if (User.Identity?.IsAuthenticated != true)
                return null;

            // Kiểm tra đúng quyền SHIPPER
            if (!User.IsInRole("SHIPPER"))
                return null;

            // Lấy UserId từ Claims
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (int.TryParse(userId, out int shipperId))
                return shipperId;

            return null;
        }
        // =====================================
        // 1. DANH SÁCH ĐƠN ĐƯỢC PHÂN CÔNG
        // =====================================

        public async Task<IActionResult> Index()
        {
            var shipperId = GetShipperId();

            if (shipperId == null)
                return RedirectToAction("Login", "Auth");

            var deliveries = await _service
                .GetAssignedDeliveriesAsync(shipperId.Value);

            return View(deliveries);
        }

        // =====================================
        // 2. CHI TIẾT ĐƠN HÀNG
        // =====================================

        public async Task<IActionResult> Details(int id)
        {
            var shipperId = GetShipperId();

            if (shipperId == null)
                return RedirectToAction("Login", "Auth");

            var delivery = await _service
                .GetDeliveryDetailsAsync(id, shipperId.Value);

            if (delivery == null)
                return NotFound();

            return View(delivery);
        }

        // =====================================
        // 3. BẮT ĐẦU GIAO HÀNG
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StartDelivery(int id)
        {
            var shipperId = GetShipperId();

            if (shipperId == null)
                return RedirectToAction("Login", "Auth");

            try
            {
                await _service.StartDeliveryAsync(id, shipperId.Value);
                TempData["Success"] = "Đã bắt đầu giao hàng.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // =====================================
        // 4. XÁC NHẬN GIAO THÀNH CÔNG
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteDelivery(int id)
        {
            var shipperId = GetShipperId();

            if (shipperId == null)
                return RedirectToAction("Login", "Auth");

            try
            {
                await _service.CompleteDeliveryAsync(id, shipperId.Value);
                TempData["Success"] = "Giao hàng thành công.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // =====================================
        // 5. GIAO HÀNG THẤT BẠI
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FailDelivery(
            int id, string reason)
        {
            var shipperId = GetShipperId();

            if (shipperId == null)
                return RedirectToAction("Login", "Auth");

            try
            {
                await _service.FailDeliveryAsync(
                    id, shipperId.Value, reason);

                TempData["Success"] = "Đã ghi nhận giao hàng thất bại.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // =====================================
        // 6. XÁC NHẬN THU COD
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmCod(int id)
        {
            var shipperId = GetShipperId();

            if (shipperId == null)
                return RedirectToAction("Login", "Auth");

            try
            {
                await _service.ConfirmCodAsync(id, shipperId.Value);
                TempData["Success"] = "Đã xác nhận thu tiền COD.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // =====================================
        // 7. LỊCH SỬ GIAO HÀNG
        // =====================================

        public async Task<IActionResult> History(int id)
        {
            var shipperId = GetShipperId();

            if (shipperId == null)
                return RedirectToAction("Login", "Auth");

            try
            {
                var history = await _service
                    .GetDeliveryHistoryAsync(id, shipperId.Value);

                ViewBag.DeliveryId = id;

                return View(history);
            }
            catch (Exception)
            {
                return NotFound();
            }
        }
    }
}
