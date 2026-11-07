
using Models;

namespace Services
{
    public interface IShipperService
    {
        // =====================================
        // 1. XEM ĐƠN ĐƯỢC PHÂN CÔNG
        // =====================================

        Task<List<Delivery>> GetAssignedDeliveriesAsync(
            int shipperId);


        // =====================================
        // 2. XEM CHI TIẾT ĐƠN GIAO HÀNG
        // =====================================

        Task<Delivery?> GetDeliveryDetailsAsync(
            int deliveryId,
            int shipperId);


        // =====================================
        // 3. BẮT ĐẦU GIAO HÀNG
        // =====================================

        Task StartDeliveryAsync(
            int deliveryId,
            int shipperId);


        // =====================================
        // 4. XÁC NHẬN GIAO HÀNG THÀNH CÔNG
        // =====================================

        Task CompleteDeliveryAsync(
            int deliveryId,
            int shipperId);


        // =====================================
        // 5. XÁC NHẬN GIAO HÀNG THẤT BẠI
        // =====================================

        Task FailDeliveryAsync(
            int deliveryId,
            int shipperId,
            string reason);


        // =====================================
        // 6. XÁC NHẬN ĐÃ THU TIỀN COD
        // =====================================

        Task ConfirmCodAsync(
            int deliveryId,
            int shipperId);


        // =====================================
        // 7. XEM LỊCH SỬ GIAO HÀNG
        // =====================================

        Task<List<OrderStatusHistory>> GetDeliveryHistoryAsync(
            int deliveryId,
            int shipperId);
    }
}
