using System;
using System.Collections.Generic;

namespace Models;

public partial class OrderItem
{
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }

    public int? ProductId { get; set; }

    public int? VariantId { get; set; }

    public string ProductName { get; set; } = null!;

    public string SizeCode { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public byte SugarLevel { get; set; }

    public byte IceLevel { get; set; }

    public string? Note { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual ICollection<OrderItemTopping> OrderItemToppings { get; set; } = new List<OrderItemTopping>();

    public virtual Product? Product { get; set; }

    public virtual Review? Review { get; set; }

    public virtual ProductVariant? Variant { get; set; }
}
