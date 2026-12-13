using Happy_Cup.Hubs;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace Happy_Cup.Realtime;

public sealed class PublishOrderChangesFilter(
    OrderChangeBuffer buffer, CoffeeGoDbContext db, IHubContext<OrderHub> hub,
    ILogger<PublishOrderChangesFilter> logger) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        await next();
        if (buffer.Committed.Count == 0) return;
        try
        {
            var ids = buffer.Committed.ToArray();
            var orders = await db.Orders.AsNoTracking().Where(o => ids.Contains(o.OrderId))
                .Select(o => new {
                    o.OrderId, o.UserId, o.OrderStatus, o.PaymentStatus,
                    ShipperId = o.Delivery != null ? o.Delivery.ShipperId : null
                }).ToListAsync();
            foreach (var order in orders)
            {
                // Deliberately exclude name, phone, address, totals and payment credentials.
                var payload = new { order.OrderId, order.OrderStatus, order.PaymentStatus };
                await hub.Clients.Group(OrderHub.Operations).SendAsync("OrderChanged", payload);
                var recipients = new[] { order.UserId, order.ShipperId }
                    .Where(id => id.HasValue).Select(id => id!.Value.ToString()).Distinct().ToArray();
                if (recipients.Length > 0)
                    await hub.Clients.Users(recipients).SendAsync("OrderChanged", payload);
            }
        }
        catch (Exception ex)
        {
            // A notification failure must never turn a committed payment/order into a failed checkout.
            logger.LogWarning(ex, "Could not publish committed order changes; clients can refresh to reconcile.");
        }
    }
}
