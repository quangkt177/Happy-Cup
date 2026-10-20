using System;
using System.Collections.Generic;

namespace Models;

public partial class CartItem
{
    public int CartItemId { get; set; }

    public int CartId { get; set; }

    public int VariantId { get; set; }

    public int Quantity { get; set; }

    public byte SugarLevel { get; set; }

    public byte IceLevel { get; set; }

    public string? Note { get; set; }

    public virtual Cart Cart { get; set; } = null!;

    public virtual ICollection<CartItemTopping> CartItemToppings { get; set; } = new List<CartItemTopping>();

    public virtual ProductVariant Variant { get; set; } = null!;
}
