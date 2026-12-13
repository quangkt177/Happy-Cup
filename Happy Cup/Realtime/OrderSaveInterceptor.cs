using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Models;

namespace Happy_Cup.Realtime;

public sealed class OrderSaveInterceptor(OrderChangeBuffer buffer) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        buffer.Saving.Clear();
        if (eventData.Context is { } db)
        {
            db.ChangeTracker.DetectChanges();
            buffer.Saving.AddRange(db.ChangeTracker.Entries<Order>()
                .Where(e => e.State is EntityState.Added or EntityState.Modified).Select(e => e.Entity));
        }
        return ValueTask.FromResult(result);
    }

    public override ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        var target = eventData.Context?.Database.CurrentTransaction is null ? buffer.Committed : buffer.Pending;
        foreach (var order in buffer.Saving)
            target.Add(order.OrderId);
        buffer.Saving.Clear();
        return ValueTask.FromResult(result);
    }
}
