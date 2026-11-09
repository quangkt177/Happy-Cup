
using Models;

namespace Services
{
    public interface IStaffService
    {
        // STAFF - Orders
        Task<List<Order>> GetAllOrdersAsync();
        Task<Order?> GetOrderByIdAsync(int orderId);

        Task ConfirmOrderAsync(int orderId, int staffId);
        Task StartPreparingAsync(int orderId, int staffId);
        Task MarkReadyAsync(int orderId, int staffId);
        Task ConfirmPickupAsync(int orderId, int staffId);
        Task ConfirmCashCounterPaymentAsync(int orderId, int staffId);

        // STAFF - Assign Shipper
        Task<List<User>> GetShippersAsync();
        Task AssignShipperAsync(
            int orderId, int shipperId, int staffId);

        // SHIPPER - Delivery
        Task<List<Delivery>> GetShipperOrdersAsync(int shipperId);

        Task StartDeliveryAsync(int orderId, int shipperId);
        Task CompleteDeliveryAsync(int orderId, int shipperId);
        Task FailDeliveryAsync(
            int orderId, int shipperId, string reason);

        // SHIPPER - COD
        Task ConfirmCodAsync(int orderId, int shipperId);

        // HISTORY
        Task<List<OrderStatusHistory>> GetOrderHistoryAsync(
            int orderId);
    }
}
