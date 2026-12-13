using Happy_Cup.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.SignalR;
using System.Reflection;
using System.Security.Claims;
using Xunit;

namespace EzCoffee.Tests;

public class OrderHubTests
{
    [Theory]
    [InlineData("ADMIN", true)]
    [InlineData("STAFF", true)]
    [InlineData("CUSTOMER", false)]
    [InlineData("SHIPPER", false)]
    public async Task OnlyOperationsRolesJoinSharedGroup(string role, bool joined)
    {
        var groups = new TestGroups();
        using var hub = new OrderHub { Context = new TestCaller(role), Groups = groups };
        await hub.OnConnectedAsync();
        Assert.Equal(joined ? 1 : 0, groups.Added.Count);
        if (joined) Assert.Equal(("test-connection", OrderHub.Operations), groups.Added.Single());
        Assert.NotNull(typeof(OrderHub).GetCustomAttribute<AuthorizeAttribute>());
        Assert.DoesNotContain(typeof(OrderHub).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly),
            method => method.Name != nameof(OrderHub.OnConnectedAsync));
    }

    private sealed class TestGroups : IGroupManager
    {
        public List<(string, string)> Added { get; } = new();
        public Task AddToGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default)
        {
            Added.Add((connectionId, groupName));
            return Task.CompletedTask;
        }
        public Task RemoveFromGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class TestCaller(string role) : HubCallerContext
    {
        public override string ConnectionId => "test-connection";
        public override string? UserIdentifier => "7";
        public override ClaimsPrincipal? User { get; } = new(new ClaimsIdentity(new[] {
            new Claim(ClaimTypes.NameIdentifier, "7"), new Claim(ClaimTypes.Role, role)
        }, "test"));
        public override IDictionary<object, object?> Items { get; } = new Dictionary<object, object?>();
        public override IFeatureCollection Features { get; } = new FeatureCollection();
        public override CancellationToken ConnectionAborted => CancellationToken.None;
        public override void Abort() { }
    }
}
