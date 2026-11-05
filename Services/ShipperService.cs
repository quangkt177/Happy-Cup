
using Microsoft.EntityFrameworkCore;
using Models;
using Repositories;

namespace Services
{
    public class ShipperService : IShipperService
    {
        private readonly IShipperRepository _repository;
        private readonly CoffeeGoDbContext _db;

        public ShipperService(
            IShipperRepository repository,
            CoffeeGoDbContext db)
        {
            _repository = repository;
            _db = db;
        }

        // =====================================
        // 1. XEM DANH SÁCH ĐƠN ĐƯỢC PHÂN CÔNG
        // =====================================

        public Task<List<Delivery>> GetAssignedDeliveriesAsync(
            int shipperId)
        {
            return _repository.GetAssignedDeliveriesAsync(shipperId);
        }


        // =====================================
        // 2. XEM CHI TIẾT ĐƠN GIAO HÀNG
        // =====================================

        public async Task<Delivery?> GetDeliveryDetailsAsync(
            int deliveryId,
            int shipperId)
        {
            return await _repository.GetDeliveryDetailsAsync(
                deliveryId, shipperId);
        }


        // =====================================
        // 3. KIỂM TRA QUYỀN VÀ TRẠNG THÁI ĐƠN
        // =====================================

        private async Task<Delivery> RequireDeliveryAsync(
            int deliveryId,
            int shipperId,
            string expectedStatus)
        {
            var delivery = await _repository.GetDeliveryDetailsAsync(
                deliveryId, shipperId);

            if (delivery == null)
                throw new Exception(
                    "Không tìm thấy đơn giao hàng hoặc đơn không thuộc về bạn.");

            if (delivery.DeliveryStatus != expectedStatus)
                throw new Exception(
                    $"Trạng thái giao hàng phải là {expectedStatus}.");

            return delivery;
        }


        // =====================================
        // 4. BẮT ĐẦU GIAO HÀNG
        // =====================================

        public async Task StartDeliveryAsync(
            int deliveryId,
            int shipperId)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var delivery = await RequireDeliveryAsync(
                deliveryId, shipperId, "ASSIGNED");

            var order = await _repository.GetOrderByIdAsync(
                delivery.OrderId);

            if (order == null)
                throw new Exception("Không tìm thấy đơn hàng.");

            if (order.OrderStatus != "ASSIGNED")
                throw new Exception("Đơn hàng chưa được phân công.");

            var now = DateTime.UtcNow;

            delivery.DeliveryStatus = "DELIVERING";
            delivery.PickedUpAt = now;

            await _repository.UpdateDeliveryAsync(delivery);

            await ChangeOrderStatusAsync(
                order,
                "DELIVERING",
                shipperId,
                "Shipper đã nhận hàng và bắt đầu giao.");

            await transaction.CommitAsync();
        }


        // =====================================
        // 5. GIAO HÀNG THÀNH CÔNG
        // =====================================

        public async Task CompleteDeliveryAsync(
            int deliveryId,
            int shipperId)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var delivery = await RequireDeliveryAsync(
                deliveryId, shipperId, "DELIVERING");

            var order = await _repository.GetOrderByIdAsync(
                delivery.OrderId);

            if (order == null)
                throw new Exception("Không tìm thấy đơn hàng.");

            if (order.OrderStatus != "DELIVERING")
                throw new Exception(
                    "Đơn hàng chưa ở trạng thái đang giao.");

            // Kiểm tra COD trước khi hoàn tất
            if (order.PaymentMethod == "COD" &&
                order.PaymentStatus != "PAID")
            {
                throw new Exception(
                    "Vui lòng xác nhận thu tiền COD trước khi hoàn tất.");
            }

            delivery.DeliveryStatus = "DELIVERED";
            delivery.DeliveredAt = DateTime.UtcNow;

            await _repository.UpdateDeliveryAsync(delivery);

            await ChangeOrderStatusAsync(
                order,
                "COMPLETED",
                shipperId,
                "Shipper giao hàng thành công.");

            await transaction.CommitAsync();
        }


        // =====================================
        // 6. GIAO HÀNG THẤT BẠI
        // =====================================

        public async Task FailDeliveryAsync(
            int deliveryId,
            int shipperId,
            string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new Exception(
                    "Vui lòng nhập lý do giao hàng thất bại.");

            reason = reason.Trim();

            if (reason.Length > 500)
                throw new Exception(
                    "Lý do giao hàng thất bại tối đa 500 ký tự.");

            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var delivery = await RequireDeliveryAsync(
                deliveryId, shipperId, "DELIVERING");

            var order = await _repository.GetOrderByIdAsync(
                delivery.OrderId);

            if (order == null)
                throw new Exception("Không tìm thấy đơn hàng.");

            if (order.OrderStatus != "DELIVERING")
                throw new Exception(
                    "Đơn hàng chưa ở trạng thái đang giao.");

            delivery.DeliveryStatus = "FAILED";
            delivery.FailureReason = reason;

            await _repository.UpdateDeliveryAsync(delivery);

            await ChangeOrderStatusAsync(
                order,
                "DELIVERY_FAILED",
                shipperId,
                "Giao hàng thất bại: " + reason);

            await transaction.CommitAsync();
        }


        // =====================================
        // 7. XÁC NHẬN ĐÃ THU TIỀN COD
        // =====================================

        public async Task ConfirmCodAsync(
            int deliveryId,
            int shipperId)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var delivery = await RequireDeliveryAsync(
                deliveryId, shipperId, "DELIVERING");

            var order = await _repository.GetOrderByIdAsync(
                delivery.OrderId);

            if (order == null)
                throw new Exception("Không tìm thấy đơn hàng.");

            if (order.PaymentMethod != "COD")
                throw new Exception(
                    "Đây không phải đơn hàng thanh toán COD.");

            if (order.PaymentStatus == "PAID")
                throw new Exception(
                    "Đơn hàng đã được thanh toán.");

            if (order.PaymentStatus != "UNPAID" &&
                order.PaymentStatus != "PENDING")
            {
                throw new Exception(
                    "Trạng thái thanh toán không hợp lệ.");
            }

            var payment = await _repository.GetPaymentByOrderIdAsync(
                order.OrderId);

            if (payment == null)
                throw new Exception(
                    "Không tìm thấy thông tin thanh toán.");

            if (payment.PaymentMethod != "COD" ||
                payment.Status != "PENDING")
            {
                throw new Exception(
                    "Thông tin thanh toán COD không hợp lệ.");
            }

            payment.Status = "SUCCESS";
            payment.PaidAt = DateTime.UtcNow;
            payment.CollectedByUserId = shipperId;

            order.PaymentStatus = "PAID";

            await _repository.UpdatePaymentAsync(payment);
            await _repository.UpdateOrderAsync(order);

            await transaction.CommitAsync();
        }


        // =====================================
        // 8. XEM LỊCH SỬ GIAO HÀNG
        // =====================================

        public async Task<List<OrderStatusHistory>>
            GetDeliveryHistoryAsync(
                int deliveryId,
                int shipperId)
        {
            var delivery = await _repository.GetDeliveryDetailsAsync(
                deliveryId, shipperId);

            if (delivery == null)
                throw new Exception(
                    "Không tìm thấy đơn giao hàng.");

            return await _repository.GetOrderStatusHistoriesAsync(
                delivery.OrderId);
        }


        // =====================================
        // 9. HELPER CẬP NHẬT TRẠNG THÁI ĐƠN
        // =====================================

        private async Task ChangeOrderStatusAsync(
            Order order,
            string newStatus,
            int shipperId,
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
                    ChangedByUserId = shipperId,
                    Note = note,
                    ChangedAt = DateTime.UtcNow
                });
        }
    }
}
