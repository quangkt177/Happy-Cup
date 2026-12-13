using Happy_Cup.Realtime;
using Happy_Cup.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Models;
using System.Security.Claims;
using Xunit;

namespace EzCoffee.Tests;

public class RealtimeTransactionTests
{
    private sealed class OrderTestDb(DbContextOptions<OrderTestDb> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder model)
        {
            var entity = model.Entity<Order>();
            entity.HasKey(o => o.OrderId);
            entity.Ignore(o => o.Delivery);
            entity.Ignore(o => o.OrderItems);
            entity.Ignore(o => o.OrderStatusHistories);
            entity.Ignore(o => o.Payments);
            entity.Ignore(o => o.Promotion);
            entity.Ignore(o => o.User);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ExplicitTransactionPublishesOnlyAfterCommit(bool commit)
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var buffer = new OrderChangeBuffer();
        var options = new DbContextOptionsBuilder<OrderTestDb>().UseSqlite(connection)
            .AddInterceptors(new OrderSaveInterceptor(buffer), new OrderTransactionInterceptor(buffer)).Options;
        await using var db = new OrderTestDb(options);
        await db.Database.EnsureCreatedAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var order = NewOrder();
        db.Add(order);
        await db.SaveChangesAsync();
        order.OrderStatus = "CONFIRMED";
        await db.SaveChangesAsync();
        Assert.Empty(buffer.Committed);
        Assert.Single(buffer.Pending);
        if (commit) await transaction.CommitAsync();
        else await transaction.RollbackAsync();
        Assert.Empty(buffer.Pending);
        Assert.Equal(commit ? 1 : 0, buffer.Committed.Count);
    }

    [Fact]
    public async Task SaveWithoutExplicitTransactionCollectsCommittedOrder()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var buffer = new OrderChangeBuffer();
        await using var db = new OrderTestDb(new DbContextOptionsBuilder<OrderTestDb>().UseSqlite(connection)
            .AddInterceptors(new OrderSaveInterceptor(buffer), new OrderTransactionInterceptor(buffer)).Options);
        await db.Database.EnsureCreatedAsync();
        var order = NewOrder();
        db.Add(order);
        await db.SaveChangesAsync();
        Assert.Contains(order.OrderId, buffer.Committed);
        Assert.Empty(buffer.Pending);
    }

    [Theory]
    [InlineData("7", null, true)]
    [InlineData("8", null, false)]
    [InlineData(null, null, false)]
    [InlineData("8", "ADMIN", true)]
    [InlineData("8", "SHIPPER", false)]
    public void OrderDetailsRequireOwnerOrOperations(string? userId, string? role, bool allowed)
    {
        var claims = new List<Claim>();
        if (userId != null) claims.Add(new Claim(ClaimTypes.NameIdentifier, userId));
        if (role != null) claims.Add(new Claim(ClaimTypes.Role, role));
        var context = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
        Assert.Equal(allowed, OrderAccess.CanRead(context, new Order { UserId = 7 }));
    }

    private static Order NewOrder() => new() {
        OrderCode = "EZ-TEST", CustomerName = "Test", CustomerPhone = "0900000000",
        OrderType = "PICKUP", OrderStatus = "PENDING", PaymentMethod = "CASH_COUNTER", PaymentStatus = "UNPAID"
    };
}
