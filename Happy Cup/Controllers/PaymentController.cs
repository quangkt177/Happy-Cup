using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Models;
using Repositories;
using Services;
using Happy_Cup.Security;

namespace Happy_Cup.Controllers
{
    public class PaymentController : Controller
    {
        private readonly CoffeeGoDbContext _context;
        private readonly IVnPaymentService _vnPaymentService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(
            CoffeeGoDbContext context,
            IVnPaymentService vnPaymentService,
            IConfiguration configuration,
            ILogger<PaymentController> logger)
        {
            _context = context;
            _vnPaymentService = vnPaymentService;
            _configuration = configuration;
            _logger = logger;
        }

        // ==============================================================
        // 1. VNPAY RETURN (Callback hiển thị cho khách hàng)
        // ==============================================================
        [HttpGet]
        public async Task<IActionResult> VnPayReturn()
        {
            var result = _vnPaymentService.ProcessCallback(Request.Query);
            if (!result.IsSignatureValid) return BadRequest("Chữ ký thanh toán không hợp lệ.");

            if (string.IsNullOrEmpty(result.OrderCode))
            {
                TempData["Error"] = "Không tìm thấy mã đơn hàng từ kết quả VNPay.";
                return RedirectToAction("Index", "Home");
            }

            var order = await _context.Orders
                .Include(o => o.Payments)
                    .ThenInclude(p => p.PaymentTransactions)
                .FirstOrDefaultAsync(o => o.OrderCode == result.OrderCode);

            if (order == null)
            {
                TempData["Error"] = $"Không tìm thấy đơn hàng {result.OrderCode} trong hệ thống.";
                return RedirectToAction("Index", "Home");
            }

            var expectedAmount = order.TotalAmount ?? (order.Subtotal - order.DiscountAmount + order.DeliveryFee);
            if (order.PaymentMethod != "VNPAY" || result.Amount != expectedAmount)
                return BadRequest("Thông tin thanh toán không khớp đơn hàng.");

            // Kiểm tra chống trùng: Nếu đơn đã được cập nhật PAID trước đó (vd do IPN hoặc reload)
            if (order.PaymentStatus == "PAID")
            {
                return RedirectToAction("OrderSuccess", "Cart", new { orderCode = order.OrderCode });
            }

            var payment = order.Payments.FirstOrDefault(p => p.PaymentMethod == "VNPAY")
                          ?? order.Payments.FirstOrDefault();

            if (result.IsSuccess)
            {
                if (payment != null)
                {
                    payment.Status = "SUCCESS";
                    payment.PaidAt = DateTime.UtcNow;
                }

                order.PaymentStatus = "PAID";

                // Kiểm tra xem transaction này đã được ghi nhận chưa (tránh trùng lặp)
                var transNo = result.VnPayTransactionNo ?? $"{DateTime.UtcNow.Ticks}";
                var existingTrans = await _context.PaymentTransactions
                    .FirstOrDefaultAsync(t => t.Provider == "VNPAY" && (t.RequestRef == order.OrderCode || t.ProviderTransactionNo == transNo));

                if (existingTrans == null)
                {
                    var trans = new PaymentTransaction
                    {
                        PaymentId = payment != null ? payment.PaymentId : 0,
                        Provider = "VNPAY",
                        RequestRef = order.OrderCode,
                        ProviderTransactionNo = transNo,
                        Amount = result.Amount > 0 ? result.Amount : (order.TotalAmount ?? order.Subtotal),
                        TransactionStatus = "SUCCESS",
                        ResponseCode = result.ResponseCode ?? "00",
                        ProcessedAt = DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow
                    };

                    if (payment != null)
                    {
                        _context.PaymentTransactions.Add(trans);
                    }
                }
                else
                {
                    existingTrans.TransactionStatus = "SUCCESS";
                    existingTrans.ResponseCode = result.ResponseCode;
                    existingTrans.ProviderTransactionNo = transNo;
                    existingTrans.ProcessedAt = DateTime.UtcNow;
                }

                _context.OrderStatusHistories.Add(new OrderStatusHistory
                {
                    OrderId = order.OrderId,
                    OldStatus = order.OrderStatus,
                    NewStatus = order.OrderStatus,
                    Note = $"Thanh toán VNPay thành công (Mã GD: {transNo})",
                    ChangedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                TempData["Success"] = "Thanh toán đơn hàng qua VNPay thành công!";
                return RedirectToAction("OrderSuccess", "Cart", new { orderCode = order.OrderCode });
            }
            else
            {
                if (payment != null && payment.Status != "SUCCESS")
                {
                    payment.Status = "FAILED";
                }

                var transNo = result.VnPayTransactionNo;
                var existingTrans = await _context.PaymentTransactions
                    .FirstOrDefaultAsync(t => t.Provider == "VNPAY" && t.RequestRef == order.OrderCode);

                if (existingTrans == null && payment != null)
                {
                    _context.PaymentTransactions.Add(new PaymentTransaction
                    {
                        PaymentId = payment.PaymentId,
                        Provider = "VNPAY",
                        RequestRef = order.OrderCode,
                        ProviderTransactionNo = transNo,
                        Amount = result.Amount > 0 ? result.Amount : (order.TotalAmount ?? order.Subtotal),
                        TransactionStatus = "FAILED",
                        ResponseCode = result.ResponseCode,
                        ProcessedAt = DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                _context.OrderStatusHistories.Add(new OrderStatusHistory
                {
                    OrderId = order.OrderId,
                    OldStatus = order.OrderStatus,
                    NewStatus = order.OrderStatus,
                    Note = $"Thanh toán VNPay không thành công: {result.Message}",
                    ChangedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();

                ViewBag.Order = order;
                ViewBag.Result = result;
                return View("PaymentFailed");
            }
        }

        // ==============================================================
        // 3. VNPAY IPN (Webhook gọi ngầm từ VNPay Server)
        // ==============================================================
        [HttpGet]
        public async Task<IActionResult> VnPayIpn()
        {
            var result = _vnPaymentService.ProcessCallback(Request.Query);

            if (!result.IsSignatureValid)
            {
                return Json(new { RspCode = "97", Message = "Invalid Signature" });
            }

            var order = await _context.Orders
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.OrderCode == result.OrderCode);

            if (order == null)
            {
                return Json(new { RspCode = "01", Message = "Order not found" });
            }

            var expectedAmount = order.TotalAmount ?? (order.Subtotal - order.DiscountAmount + order.DeliveryFee);
            if (order.PaymentMethod != "VNPAY" || result.Amount != expectedAmount)
            {
                return Json(new { RspCode = "04", Message = "Invalid amount" });
            }

            if (order.PaymentStatus == "PAID")
            {
                return Json(new { RspCode = "02", Message = "Order already confirmed" });
            }

            var payment = order.Payments.FirstOrDefault(p => p.PaymentMethod == "VNPAY")
                          ?? order.Payments.FirstOrDefault();

            if (result.IsSuccess)
            {
                if (payment != null)
                {
                    payment.Status = "SUCCESS";
                    payment.PaidAt = DateTime.UtcNow;
                }
                order.PaymentStatus = "PAID";

                if (payment != null)
                {
                    _context.PaymentTransactions.Add(new PaymentTransaction
                    {
                        PaymentId = payment.PaymentId,
                        Provider = "VNPAY",
                        RequestRef = order.OrderCode,
                        ProviderTransactionNo = result.VnPayTransactionNo,
                        Amount = result.Amount,
                        TransactionStatus = "SUCCESS",
                        ResponseCode = result.ResponseCode,
                        ProcessedAt = DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                _context.OrderStatusHistories.Add(new OrderStatusHistory
                {
                    OrderId = order.OrderId,
                    OldStatus = order.OrderStatus,
                    NewStatus = order.OrderStatus,
                    Note = "VNPay IPN xác nhận thanh toán thành công",
                    ChangedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                return Json(new { RspCode = "00", Message = "Confirm Success" });
            }
            else
            {
                if (payment != null)
                {
                    payment.Status = "FAILED";
                }
                await _context.SaveChangesAsync();
                return Json(new { RspCode = "00", Message = "Confirm Success" });
            }
        }

        // ==============================================================
        // 4. RETRY PAYMENT (Thanh toán lại cho đơn VNPay chưa thanh toán)
        // ==============================================================
        [HttpGet]
        public async Task<IActionResult> RetryPayment(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction("Index", "Home");
            }

            if (!OrderAccess.CanRead(HttpContext, order)) return NotFound();
            if (order.PaymentMethod != "VNPAY") return BadRequest("Đơn hàng không sử dụng VNPay.");
            if (order.PaymentStatus == "PAID")
            {
                TempData["Success"] = "Đơn hàng này đã được thanh toán.";
                return RedirectToAction("OrderSuccess", "Cart", new { orderCode = order.OrderCode });
            }

            var amount = order.TotalAmount ?? (order.Subtotal - order.DiscountAmount + order.DeliveryFee);
            var vnpayUrl = _vnPaymentService.CreatePaymentUrl(
                HttpContext,
                order,
                amount,
                $"Thanh toan lai don hang {order.OrderCode}");

            return Redirect(vnpayUrl);
        }
    }
}
