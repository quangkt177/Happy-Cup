using System;
using System.Collections.Generic;

namespace Models;

public partial class Cart
{
    public int CartId { get; set; }

    public int? UserId { get; set; }

    public Guid? GuestToken { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual User? User { get; set; }
}
