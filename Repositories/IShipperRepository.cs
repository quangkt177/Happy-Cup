
using Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositories
{
    public interface IShipperRepository
    {
        // =====================================
        // 1. QUẢN LÝ ĐƠN GIAO HÀNG
        // =====================================

        // Lấy danh sách đơn hàng được phân công cho Shipper
        Task<List<Delivery>> GetAssignedDeliveriesAsync(
            int shipperId);

        // Lấy chi tiết đơn giao hàng
        // Chỉ cho phép Shipper xem đơn được phân công cho mình
        Task<Delivery?> GetDeliveryDetailsAsync(
            int deliveryId,
            int shipperId);

        // Cập nhật thông tin giao hàng
        Task UpdateDeliveryAsync(Delivery delivery);


        // =====================================
        // 2. CẬP NHẬT TRẠNG THÁI ĐƠN HÀNG
        // =====================================

        // Lấy thông tin đơn hàng
        Task<Order?> GetOrderByIdAsync(int orderId);

        // Cập nhật trạng thái đơn hàng
        Task UpdateOrderAsync(Order order);


        // =====================================
        // 3. LỊCH SỬ GIAO HÀNG
        // =====================================

        // Thêm lịch sử thay đổi trạng thái
        Task AddOrderStatusHistoryAsync(
            OrderStatusHistory history);

        // Lấy lịch sử trạng thái đơn hàng
        Task<List<OrderStatusHistory>>
            GetOrderStatusHistoriesAsync(int orderId);


        // =====================================
        // 4. THANH TOÁN COD
        // =====================================

        // Lấy thông tin thanh toán theo OrderId
        Task<Payment?> GetPaymentByOrderIdAsync(
            int orderId);

        // Cập nhật thông tin thanh toán COD
        Task UpdatePaymentAsync(Payment payment);
    }
}
