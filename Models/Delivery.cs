using System;
using System.Collections.Generic;

namespace Models;

public partial class Delivery
{
    public int DeliveryId { get; set; }

    public int OrderId { get; set; }

    public int? ShipperId { get; set; }

    public string DeliveryStatus { get; set; } = null!;

    public decimal DeliveryFee { get; set; }

    public DateTime? AssignedAt { get; set; }

    public DateTime? PickedUpAt { get; set; }

    public DateTime? DeliveredAt { get; set; }

    public string? FailureReason { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual User? Shipper { get; set; }
}
