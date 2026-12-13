using Models;

namespace Happy_Cup.Realtime;

// One buffer per HTTP request / DbContext scope. Nothing is sent before commit.
public sealed class OrderChangeBuffer
{
    public List<Order> Saving { get; } = new();
    public HashSet<int> Pending { get; } = new();
    public HashSet<int> Committed { get; } = new();
}
