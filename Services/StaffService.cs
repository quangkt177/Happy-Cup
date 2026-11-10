using Microsoft.EntityFrameworkCore;
using Models;
using Repositories;

namespace Services
{
    public class StaffService : IStaffService
    {
        private readonly IStaffRepository _repository;
        private readonly CoffeeGoDbContext _db;

        public StaffService(
            IStaffRepository repository,
            CoffeeGoDbContext db)
        {
            _repository = repository;
            _db = db;
        }

        // =========================
        // 1. XEM ĐƠN HÀNG
        // =========================

        public Task<List<Order>> GetAllOrdersAsync()
        {
            return _repository.GetAllOrdersAsync();
        }

        public Task<Order?> GetOrderByIdAsync(int orderId)
        {
            return _repository.GetOrderByIdAsync(orderId);
        }

        // =========================
        // 2. XỬ LÝ TRẠNG THÁI
        // =========================

        private async Task ChangeStatusAsync(
            int orderId,
            string expectedStatus,
            string newStatus,
            int? userId,
            string note)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var order = await _repository.GetOrderByIdAsync(orderId)
                ?? throw new Exception("Không tìm thấy đơn hàng.");

            if (order.OrderStatus != expectedStatus)
                throw new Exception(
                    $"Đơn phải ở trạng thái {expectedStatus}.");

            var oldStatus = order.OrderStatus;
            order.OrderStatus = newStatus;

            if (newStatus == "CONFIRMED")
                order.ConfirmedAt = DateTime.UtcNow;

            if (newStatus == "COMPLETED")
                order.CompletedAt = DateTime.UtcNow;

            await _repository.UpdateOrderAsync(order);

            await _repository.AddOrderStatusHistoryAsync(
                new OrderStatusHistory
                {
                    OrderId = orderId,
                    OldStatus = oldStatus,
                    NewStatus = newStatus,
                    ChangedByUserId = userId > 0 ? userId : null,
                    Note = note,
                    ChangedAt = DateTime.UtcNow
                });

            await transaction.CommitAsync();
        }

        // Staff xác nhận đơn
        public async Task ConfirmOrderAsync(int orderId, int staffId)
        {
            var order = await _repository.GetOrderByIdAsync(orderId)
                ?? throw new Exception("Không tìm thấy đơn hàng.");

            if (order.PaymentMethod == "VNPAY" &&
                order.PaymentStatus != "PAID")
            {
                throw new Exception(
                    "Khách chưa thanh toán VNPAY thành công.");
            }

            await ChangeStatusAsync(
                orderId, "PENDING", "CONFIRMED",
                staffId, "Staff xác nhận đơn hàng");
        }

        // Staff bắt đầu pha chế
        public Task StartPreparingAsync(int orderId, int staffId)
        {
            return ChangeStatusAsync(
                orderId, "CONFIRMED", "PREPARING",
                staffId, "Bắt đầu chuẩn bị đơn hàng");
        }

        // Staff đánh dấu đơn đã sẵn sàng
        public async Task MarkReadyAsync(int orderId, int staffId)
        {
            var order = await _repository.GetOrderByIdAsync(orderId)
                ?? throw new Exception("Không tìm thấy đơn hàng.");

            string readyStatus = order.OrderType switch
            {
                "PICKUP" => "READY_FOR_PICKUP",
                "DELIVERY" => "READY_FOR_DELIVERY",
                _ => throw new Exception("Loại đơn không hợp lệ.")
            };

            await ChangeStatusAsync(
                orderId, "PREPARING", readyStatus,
                staffId, "Đơn hàng đã chuẩn bị xong");
        }

        // Staff xác nhận khách đã nhận Take Away
        public async Task ConfirmPickupAsync(int orderId, int staffId)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var order = await _repository.GetOrderByIdAsync(orderId)
                ?? throw new Exception("Không tìm thấy đơn hàng.");

            if (order.OrderType != "PICKUP")
                throw new Exception("Đây không phải đơn Take Away.");

            if (order.OrderStatus != "READY_FOR_PICKUP")
                throw new Exception("Đơn chưa ở trạng thái sẵn sàng nhận món.");

            // Tự động cập nhật thu tiền mặt nếu chưa thanh toán tại quầy
            if (order.PaymentMethod == "CASH_COUNTER" && order.PaymentStatus != "PAID")
            {
                var payment = await _repository.GetPaymentByOrderIdAsync(orderId);
                if (payment != null)
                {
                    payment.Status = "SUCCESS";
                    payment.PaidAt = DateTime.UtcNow;
                    payment.CollectedByUserId = staffId > 0 ? staffId : null;
                    await _repository.UpdatePaymentAsync(payment);
                }
                order.PaymentStatus = "PAID";
            }

            var oldStatus = order.OrderStatus;
            order.OrderStatus = "COMPLETED";
            order.CompletedAt = DateTime.UtcNow;

            await _repository.UpdateOrderAsync(order);

            await _repository.AddOrderStatusHistoryAsync(
                new OrderStatusHistory
                {
                    OrderId = orderId,
                    OldStatus = oldStatus,
                    NewStatus = "COMPLETED",
                    ChangedByUserId = staffId > 0 ? staffId : null,
                    Note = "Khách đã nhận hàng tại quầy (Hoàn tất đơn)",
                    ChangedAt = DateTime.UtcNow
                });

            await transaction.CommitAsync();
        }

        // Staff thu tiền mặt tại quầy (CASH_COUNTER)
        public async Task ConfirmCashCounterPaymentAsync(int orderId, int staffId)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var order = await _repository.GetOrderByIdAsync(orderId)
                ?? throw new Exception("Không tìm thấy đơn hàng.");

            if (order.PaymentMethod != "CASH_COUNTER")
                throw new Exception("Đơn hàng không thuộc hình thức thanh toán tiền mặt tại quầy.");

            if (order.PaymentStatus == "PAID")
                throw new Exception("Đơn hàng đã được thanh toán trước đó.");

            var payment = await _repository.GetPaymentByOrderIdAsync(orderId)
                ?? throw new Exception("Không tìm thấy thông tin thanh toán.");

            payment.Status = "SUCCESS";
            payment.PaidAt = DateTime.UtcNow;
            payment.CollectedByUserId = staffId > 0 ? staffId : null;

            order.PaymentStatus = "PAID";

            await _repository.UpdatePaymentAsync(payment);
            await _repository.UpdateOrderAsync(order);

            await _repository.AddOrderStatusHistoryAsync(new OrderStatusHistory
            {
                OrderId = orderId,
                OldStatus = order.OrderStatus,
                NewStatus = order.OrderStatus,
                ChangedByUserId = staffId > 0 ? staffId : null,
                Note = "Nhân viên đã thu tiền mặt tại quầy (CASH)",
                ChangedAt = DateTime.UtcNow
            });

            await transaction.CommitAsync();
        }

        // =========================
        // 3. PHÂN CÔNG SHIPPER
        // =========================

        public Task<List<User>> GetShippersAsync()
        {
            return _repository.GetShippersAsync();
        }

        public async Task AssignShipperAsync(
            int orderId, int shipperId, int staffId)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var order = await _repository.GetOrderByIdAsync(orderId)
                ?? throw new Exception("Không tìm thấy đơn hàng.");

            if (order.OrderType != "DELIVERY")
                throw new Exception("Chỉ phân công đơn Delivery.");

            if (order.OrderStatus != "READY_FOR_DELIVERY")
                throw new Exception("Đơn chưa sẵn sàng giao.");

            var shipper = await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u =>
                    u.UserId == shipperId &&
                    u.IsActive &&
                    u.Role.RoleName == "SHIPPER");

            if (shipper == null)
                throw new Exception("Shipper không hợp lệ.");

            var delivery =
                await _repository.GetDeliveryByOrderIdAsync(orderId);

            if (delivery == null)
            {
                delivery = new Delivery
                {
                    OrderId = orderId,
                    ShipperId = shipperId,
                    DeliveryFee = order.DeliveryFee,
                    DeliveryStatus = "ASSIGNED",
                    AssignedAt = DateTime.UtcNow
                };

                await _repository.AddDeliveryAsync(delivery);
            }
            else
            {
                if (delivery.ShipperId != null)
                    throw new Exception("Đơn đã có shipper.");

                delivery.ShipperId = shipperId;
                delivery.DeliveryStatus = "ASSIGNED";
                delivery.AssignedAt = DateTime.UtcNow;

                await _repository.UpdateDeliveryAsync(delivery);
            }

            order.OrderStatus = "ASSIGNED";
            await _repository.UpdateOrderAsync(order);

            await _repository.AddOrderStatusHistoryAsync(
                new OrderStatusHistory
                {
                    OrderId = orderId,
                    OldStatus = "READY_FOR_DELIVERY",
                    NewStatus = "ASSIGNED",
                    ChangedByUserId = staffId > 0 ? staffId : null,
                    Note = $"Phân công shipper ID {shipperId}",
                    ChangedAt = DateTime.UtcNow
                });

            await transaction.CommitAsync();
        }

        // =========================
        // 4. SHIPPER
        // =========================

        public Task<List<Delivery>> GetShipperOrdersAsync(
            int shipperId)
        {
            return _repository.GetShipperDeliveriesAsync(shipperId);
        }

        private async Task<Delivery> RequireDeliveryAsync(
            int orderId, int shipperId, string expectedStatus)
        {
            var delivery =
                await _repository.GetDeliveryByOrderIdAsync(orderId)
                ?? throw new Exception("Không có thông tin giao hàng.");

            if (delivery.ShipperId != shipperId)
                throw new Exception("Đơn không thuộc shipper này.");

            if (delivery.DeliveryStatus != expectedStatus)
                throw new Exception(
                    $"Trạng thái giao hàng phải là {expectedStatus}.");

            return delivery;
        }

        // Shipper bắt đầu giao
        public async Task StartDeliveryAsync(
            int orderId, int shipperId)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var delivery = await RequireDeliveryAsync(
                orderId, shipperId, "ASSIGNED");

            var order = await _repository.GetOrderByIdAsync(orderId)
                ?? throw new Exception("Không tìm thấy đơn hàng.");

            if (order.OrderStatus != "ASSIGNED")
                throw new Exception("Trạng thái đơn không hợp lệ.");

            delivery.DeliveryStatus = "DELIVERING";
            delivery.PickedUpAt = DateTime.UtcNow;
            await _repository.UpdateDeliveryAsync(delivery);

            await ChangeStatusWithoutTransactionAsync(
                order, "DELIVERING", shipperId,
                "Shipper bắt đầu giao hàng");

            await transaction.CommitAsync();
        }

        // Shipper giao thành công
        public async Task CompleteDeliveryAsync(
            int orderId, int shipperId)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var delivery = await RequireDeliveryAsync(
                orderId, shipperId, "DELIVERING");

            var order = await _repository.GetOrderByIdAsync(orderId)
                ?? throw new Exception("Không tìm thấy đơn hàng.");

            if (order.OrderStatus != "DELIVERING")
                throw new Exception("Đơn chưa ở trạng thái đang giao.");

            // Với COD, phải xác nhận đã thu tiền trước
            if (order.PaymentMethod == "COD" &&
                order.PaymentStatus != "PAID")
                throw new Exception(
                    "Cần xác nhận đã thu tiền COD trước.");

            delivery.DeliveryStatus = "DELIVERED";
            delivery.DeliveredAt = DateTime.UtcNow;
            await _repository.UpdateDeliveryAsync(delivery);

            await ChangeStatusWithoutTransactionAsync(
                order, "COMPLETED", shipperId,
                "Giao hàng thành công");

            await transaction.CommitAsync();
        }

        // Shipper giao thất bại
        public async Task FailDeliveryAsync(
            int orderId, int shipperId, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new Exception("Cần nhập lý do giao thất bại.");

            if (reason.Length > 500)
                throw new Exception("Lý do tối đa 500 ký tự.");

            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var delivery = await RequireDeliveryAsync(
                orderId, shipperId, "DELIVERING");

            var order = await _repository.GetOrderByIdAsync(orderId)
                ?? throw new Exception("Không tìm thấy đơn hàng.");

            if (order.OrderStatus != "DELIVERING")
                throw new Exception("Đơn chưa ở trạng thái đang giao.");

            delivery.DeliveryStatus = "FAILED";
            delivery.FailureReason = reason;
            await _repository.UpdateDeliveryAsync(delivery);

            await ChangeStatusWithoutTransactionAsync(
                order, "DELIVERY_FAILED", shipperId,
                $"Giao thất bại: {reason}");

            await transaction.CommitAsync();
        }

        // =========================
        // 5. THANH TOÁN COD
        // =========================

        public async Task ConfirmCodAsync(
            int orderId, int shipperId)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            await RequireDeliveryAsync(
                orderId, shipperId, "DELIVERING");

            var order = await _repository.GetOrderByIdAsync(orderId)
                ?? throw new Exception("Không tìm thấy đơn hàng.");

            if (order.PaymentMethod != "COD")
                throw new Exception("Đây không phải đơn COD.");

            if (order.PaymentStatus == "PAID")
                throw new Exception("Đơn đã được thanh toán.");

            if (order.PaymentStatus != "UNPAID" &&
                order.PaymentStatus != "PENDING")
                throw new Exception("Trạng thái thanh toán không hợp lệ.");

            var payment =
                await _repository.GetPaymentByOrderIdAsync(orderId)
                ?? throw new Exception(
                    "Không tìm thấy bản ghi thanh toán COD.");

            if (payment.PaymentMethod != "COD" ||
                payment.Status != "PENDING")
                throw new Exception(
                    "Bản ghi thanh toán COD không hợp lệ.");

            payment.Status = "SUCCESS";
            payment.PaidAt = DateTime.UtcNow;
            payment.CollectedByUserId = shipperId;

            order.PaymentStatus = "PAID";

            await _repository.UpdatePaymentAsync(payment);
            await _repository.UpdateOrderAsync(order);

            await transaction.CommitAsync();
        }

        // =========================
        // 6. LỊCH SỬ TRẠNG THÁI
        // =========================

        public Task<List<OrderStatusHistory>>
            GetOrderHistoryAsync(int orderId)
        {
            return _repository.GetOrderStatusHistoriesAsync(orderId);
        }

        // Helper dùng khi transaction đã được mở
        private async Task ChangeStatusWithoutTransactionAsync(
            Order order,
            string newStatus,
            int userId,
            string note)
        {
            string oldStatus = order.OrderStatus;
            order.OrderStatus = newStatus;

            if (newStatus == "COMPLETED")
                order.CompletedAt = DateTime.UtcNow;

            await _repository.UpdateOrderAsync(order);

            await _repository.AddOrderStatusHistoryAsync(
                new OrderStatusHistory
                {
                    OrderId = order.OrderId,
                    OldStatus = oldStatus,
                    NewStatus = newStatus,
                    ChangedByUserId = userId > 0 ? userId : null,
                    Note = note,
                    ChangedAt = DateTime.UtcNow
                });
        }
    }
}
