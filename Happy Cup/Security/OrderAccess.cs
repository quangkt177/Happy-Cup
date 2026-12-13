using System.Security.Claims;
using Models;

namespace Happy_Cup.Security;

public static class OrderAccess
{
    private const string SessionKey = "ez_recent_guest_orders";

    public static void RememberGuestOrder(HttpContext context, int orderId)
    {
        var ids = ReadGuestOrders(context).Append(orderId).Distinct().TakeLast(30);
        context.Session.SetString(SessionKey, string.Join(',', ids));
    }

    public static bool CanRead(HttpContext context, Order order)
    {
        var principal = context.User;
        if (principal.IsInRole("ADMIN") || principal.IsInRole("STAFF")) return true;
        if (order.UserId.HasValue)
            return principal.FindFirstValue(ClaimTypes.NameIdentifier) == order.UserId.Value.ToString();
        return ReadGuestOrders(context).Contains(order.OrderId);
    }

    private static IEnumerable<int> ReadGuestOrders(HttpContext context) =>
        (context.Session.GetString(SessionKey) ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(value => int.TryParse(value, out var id) ? id : 0).Where(id => id > 0);
}
