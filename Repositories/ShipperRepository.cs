
using Microsoft.EntityFrameworkCore;
using Models;

namespace Repositories
{
    public class ShipperRepository : IShipperRepository
    {
        private readonly CoffeeGoDbContext _context;

        public ShipperRepository(CoffeeGoDbContext context)
        {
            _context = context;
        }

        // =====================================
        // 1. QUẢN LÝ ĐƠN GIAO HÀNG
        // =====================================

        // Lấy danh sách đơn được phân công cho Shipper
        public async Task<List<Delivery>> GetAssignedDeliveriesAsync(
            int shipperId)
        {
            return await _context.Deliveries
                .AsNoTracking()
                .Include(d => d.Order)
                    .ThenInclude(o => o.OrderItems)
                .Where(d => d.ShipperId == shipperId)
                .OrderByDescending(d => d.AssignedAt)
                .ToListAsync();
        }

        // Lấy chi tiết đơn giao hàng
        // Đảm bảo Shipper chỉ xem đơn của chính mình
        public async Task<Delivery?> GetDeliveryDetailsAsync(
            int deliveryId,
            int shipperId)
        {
            return await _context.Deliveries
                .Include(d => d.Order)
                    .ThenInclude(o => o.OrderItems)
                .Include(d => d.Order)
                    .ThenInclude(o => o.Payments)
                .FirstOrDefaultAsync(d =>
                    d.DeliveryId == deliveryId &&
                    d.ShipperId == shipperId);
        }

        // Cập nhật thông tin giao hàng
        public async Task UpdateDeliveryAsync(Delivery delivery)
        {
            if (_context.Entry(delivery).State ==
                EntityState.Detached)
            {
                _context.Deliveries.Update(delivery);
            }

            await _context.SaveChangesAsync();
        }


        // =====================================
        // 2. CẬP NHẬT TRẠNG THÁI ĐƠN HÀNG
        // =====================================

        // Lấy đơn hàng theo ID
        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            return await _context.Orders
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }

        // Cập nhật trạng thái đơn hàng
        public async Task UpdateOrderAsync(Order order)
        {
            if (_context.Entry(order).State ==
                EntityState.Detached)
            {
                _context.Orders.Update(order);
            }

            await _context.SaveChangesAsync();
        }


        // =====================================
        // 3. LỊCH SỬ GIAO HÀNG
        // =====================================

        // Thêm lịch sử thay đổi trạng thái
        public async Task AddOrderStatusHistoryAsync(
            OrderStatusHistory history)
        {
            await _context.OrderStatusHistories.AddAsync(history);

            await _context.SaveChangesAsync();
        }

        // Lấy lịch sử trạng thái của đơn hàng
        public async Task<List<OrderStatusHistory>>
            GetOrderStatusHistoriesAsync(int orderId)
        {
            return await _context.OrderStatusHistories
                .AsNoTracking()
                .Include(h => h.ChangedByUser)
                .Where(h => h.OrderId == orderId)
                .OrderByDescending(h => h.ChangedAt)
                .ToListAsync();
        }


        // =====================================
        // 4. THANH TOÁN COD
        // =====================================

        // Lấy thanh toán theo OrderId
        public async Task<Payment?> GetPaymentByOrderIdAsync(
            int orderId)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderId == orderId);
        }

        // Cập nhật thông tin thanh toán
        public async Task UpdatePaymentAsync(Payment payment)
        {
            if (_context.Entry(payment).State ==
                EntityState.Detached)
            {
                _context.Payments.Update(payment);
            }

            await _context.SaveChangesAsync();
        }
    }
}
