using System;
using System.Collections.Generic;

namespace Models;

public partial class CartItemTopping
{
    public int CartItemId { get; set; }

    public int ToppingId { get; set; }

    public int Quantity { get; set; }

    public virtual CartItem CartItem { get; set; } = null!;

    public virtual Topping Topping { get; set; } = null!;
}
