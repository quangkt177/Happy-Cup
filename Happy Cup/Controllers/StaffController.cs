using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace Happy_Cup.Controllers
{
    [Authorize(Roles = "STAFF")]
    [Route("Staff")]
    public class StaffController : Controller
    {
        private readonly IStaffService _staffService;

        public StaffController(IStaffService staffService)
        {
            _staffService = staffService;
        }

        // =====================================
        // 1. DANH SÁCH ĐƠN HÀNG
        // GET: /Staff
        // GET: /Staff/Index
        // =====================================

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var orders = await _staffService.GetAllOrdersAsync();
            return View(orders);
        }

        // =====================================
        // 2. CHI TIẾT ĐƠN HÀNG
        // GET: /Staff/Details/1
        // =====================================

        [HttpGet("Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _staffService.GetOrderByIdAsync(id);

            if (order == null)
                return NotFound();

            ViewBag.History =
                await _staffService.GetOrderHistoryAsync(id);

            return View(order);
        }

        // =====================================
        // 3. XÁC NHẬN ĐƠN
        // POST: /Staff/Confirm/1
        // =====================================

        [HttpPost("Confirm/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            return await ExecuteOrderActionAsync(
                id,
                staffId => _staffService.ConfirmOrderAsync(
                    id, staffId),
                "Đã xác nhận đơn hàng.");
        }

        // =====================================
        // 4. BẮT ĐẦU PHA CHẾ
        // POST: /Staff/Preparing/1
        // =====================================

        [HttpPost("Preparing/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Preparing(int id)
        {
            return await ExecuteOrderActionAsync(
                id,
                staffId => _staffService.StartPreparingAsync(
                    id, staffId),
                "Đơn hàng đã chuyển sang trạng thái Đang pha chế.");
        }

        // =====================================
        // 5. ĐƠN ĐÃ SẴN SÀNG
        // POST: /Staff/Ready/1
        // =====================================

        [HttpPost("Ready/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ready(int id)
        {
            return await ExecuteOrderActionAsync(
                id,
                staffId => _staffService.MarkReadyAsync(
                    id, staffId),
                "Đơn hàng đã sẵn sàng.");
        }

        // =====================================
        // 6. XÁC NHẬN KHÁCH TAKE AWAY
        // POST: /Staff/Pickup/1
        // =====================================

        [HttpPost("Pickup/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pickup(int id)
        {
            return await ExecuteOrderActionAsync(
                id,
                staffId => _staffService.ConfirmPickupAsync(
                    id, staffId),
                "Khách đã nhận hàng thành công.");
        }

        // =====================================
        // 6.1. XÁC NHẬN THU TIỀN TẠI QUẦY (CASH)
        // POST: /Staff/ConfirmCash/1
        // =====================================

        [HttpPost("ConfirmCash/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmCash(int id)
        {
            return await ExecuteOrderActionAsync(
                id,
                staffId => _staffService.ConfirmCashCounterPaymentAsync(
                    id, staffId),
                "Đã xác nhận thu tiền mặt tại quầy thành công.");
        }

        // =====================================
        // 7. GIAO DIỆN PHÂN CÔNG SHIPPER
        // GET: /Staff/AssignShipper/1
        // =====================================

        [HttpGet("AssignShipper/{id:int}")]
        public async Task<IActionResult> AssignShipper(int id)
        {
            var order = await _staffService.GetOrderByIdAsync(id);

            if (order == null)
                return NotFound();

            if (order.OrderType != "DELIVERY" ||
                order.OrderStatus != "READY_FOR_DELIVERY")
            {
                TempData["Error"] =
                    "Đơn hàng chưa đủ điều kiện phân công.";
                return RedirectToAction(nameof(Details),
                    new { id });
            }

            ViewBag.Order = order;
            var shippers = await _staffService.GetShippersAsync();

            return View(shippers);
        }

        // =====================================
        // 8. LƯU PHÂN CÔNG SHIPPER
        // POST: /Staff/AssignShipper/1
        // =====================================

        [HttpPost("AssignShipper/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignShipper(
            int id, int shipperId)
        {
            return await ExecuteOrderActionAsync(
                id,
                staffId => _staffService.AssignShipperAsync(
                    id, shipperId, staffId),
                "Đã phân công Shipper thành công.");
        }

        // =====================================
        // 9. XEM LỊCH SỬ TRẠNG THÁI
        // GET: /Staff/History/1
        // =====================================

        [HttpGet("History/{id:int}")]
        public async Task<IActionResult> History(int id)
        {
            var order = await _staffService.GetOrderByIdAsync(id);

            if (order == null)
                return NotFound();

            ViewBag.Order = order;

            var history =
                await _staffService.GetOrderHistoryAsync(id);

            return View(history);
        }

        // =====================================
        // HELPER: XỬ LÝ THAO TÁC STAFF
        // =====================================

        private async Task<IActionResult> ExecuteOrderActionAsync(
            int orderId,
            Func<int, Task> action,
            string successMessage)
        {
            try
            {
                int staffId = 0;
                var userIdStr = User?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(userIdStr, out var parsedId) && parsedId > 0)
                {
                    staffId = parsedId;
                }

                await action(staffId);

                TempData["Success"] = successMessage;
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details),
                new { id = orderId });
        }
    }
}
