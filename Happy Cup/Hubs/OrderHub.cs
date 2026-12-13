using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Happy_Cup.Hubs;

[Authorize]
public sealed class OrderHub : Hub
{
    public const string Operations = "order-operations";

    public override async Task OnConnectedAsync()
    {
        // Clients cannot choose a group or subscribe to an arbitrary order.
        if (Context.User!.IsInRole("ADMIN") || Context.User.IsInRole("STAFF"))
            await Groups.AddToGroupAsync(Context.ConnectionId, Operations);
        await base.OnConnectedAsync();
    }
}
