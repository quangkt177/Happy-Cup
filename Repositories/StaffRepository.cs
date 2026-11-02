
using Microsoft.EntityFrameworkCore;
using Models;

namespace Repositories
{
    public class StaffRepository : IStaffRepository
    {
        private readonly CoffeeGoDbContext _context;

        public StaffRepository(CoffeeGoDbContext context)
        {
            _context = context;
        }

        // =====================================
        // 1. QUẢN LÝ ĐƠN HÀNG
        // =====================================

        // Lấy tất cả đơn hàng, mới nhất trước
        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        // Lấy chi tiết một đơn hàng
        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.Delivery)
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }

        // Cập nhật đơn hàng
        public async Task UpdateOrderAsync(Order order)
        {
            // Hỗ trợ cả entity đã được tracking
            // và entity được truyền vào từ bên ngoài
            if (_context.Entry(order).State ==
                EntityState.Detached)
            {
                _context.Orders.Update(order);
            }

            await _context.SaveChangesAsync();
        }

        // =====================================
        // 2. LỊCH SỬ TRẠNG THÁI ĐƠN HÀNG
        // =====================================

        // Thêm một bản ghi lịch sử
        public async Task AddOrderStatusHistoryAsync(
            OrderStatusHistory history)
        {
            await _context.OrderStatusHistories
                .AddAsync(history);

            await _context.SaveChangesAsync();
        }

        // Xem lịch sử của một đơn hàng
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
        // 3. QUẢN LÝ SHIPPER
        // =====================================

        // Lấy danh sách shipper đang hoạt động
        public async Task<List<User>> GetShippersAsync()
        {
            return await _context.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .Where(u => u.Role.RoleName == "SHIPPER"
                         && u.IsActive == true)
                .OrderBy(u => u.FullName)
                .ToListAsync();
        }

        // Lấy thông tin giao hàng theo OrderId
        public async Task<Delivery?> GetDeliveryByOrderIdAsync(
            int orderId)
        {
            return await _context.Deliveries
                .Include(d => d.Order)
                .Include(d => d.Shipper)
                .FirstOrDefaultAsync(d => d.OrderId == orderId);
        }

        // Thêm thông tin giao hàng
        public async Task AddDeliveryAsync(Delivery delivery)
        {
            await _context.Deliveries.AddAsync(delivery);
            await _context.SaveChangesAsync();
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

        // Lấy đơn hàng được phân công cho shipper
        public async Task<List<Delivery>>
            GetShipperDeliveriesAsync(int shipperId)
        {
            return await _context.Deliveries
                .AsNoTracking()
                .Include(d => d.Order)
                .Where(d => d.ShipperId == shipperId)
                .OrderByDescending(d => d.Order.CreatedAt)
                .ToListAsync();
        }

        // =====================================
        // 4. QUẢN LÝ THANH TOÁN COD
        // =====================================

        // Lấy thông tin thanh toán của đơn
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
