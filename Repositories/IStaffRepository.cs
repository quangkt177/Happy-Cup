
using Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositories
{
    public interface IStaffRepository
    {
        // ===== QUẢN LÝ ĐƠN HÀNG =====

        // Lấy danh sách tất cả đơn hàng
        Task<List<Order>> GetAllOrdersAsync();

        // Lấy chi tiết đơn hàng theo ID
        Task<Order?> GetOrderByIdAsync(int orderId);

        // Lưu thay đổi thông tin đơn hàng
        Task UpdateOrderAsync(Order order);


        // ===== LỊCH SỬ TRẠNG THÁI =====

        // Thêm lịch sử thay đổi trạng thái
        Task AddOrderStatusHistoryAsync(
            OrderStatusHistory history);

        // Xem lịch sử trạng thái của một đơn
        Task<List<OrderStatusHistory>>
            GetOrderStatusHistoriesAsync(int orderId);


        // ===== QUẢN LÝ SHIPPER =====

        // Lấy danh sách Shipper
        Task<List<User>> GetShippersAsync();

        // Lấy thông tin giao hàng theo OrderId
        Task<Delivery?> GetDeliveryByOrderIdAsync(
            int orderId);

        // Thêm thông tin giao hàng
        Task AddDeliveryAsync(Delivery delivery);

        // Cập nhật thông tin giao hàng
        Task UpdateDeliveryAsync(Delivery delivery);

        // Lấy danh sách đơn hàng của Shipper
        Task<List<Delivery>> GetShipperDeliveriesAsync(
            int shipperId);


        // ===== THANH TOÁN COD =====

        // Lấy thanh toán theo OrderId
        Task<Payment?> GetPaymentByOrderIdAsync(
            int orderId);

        // Cập nhật trạng thái thanh toán
        Task UpdatePaymentAsync(Payment payment);
    }
}
