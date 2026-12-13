using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Happy_Cup.Realtime;

public sealed class OrderTransactionInterceptor(OrderChangeBuffer buffer) : DbTransactionInterceptor
{
    public override Task TransactionCommittedAsync(DbTransaction transaction,
        TransactionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        buffer.Committed.UnionWith(buffer.Pending);
        buffer.Pending.Clear();
        return Task.CompletedTask;
    }

    public override Task TransactionRolledBackAsync(DbTransaction transaction,
        TransactionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        buffer.Pending.Clear();
        buffer.Saving.Clear();
        return Task.CompletedTask;
    }
}
