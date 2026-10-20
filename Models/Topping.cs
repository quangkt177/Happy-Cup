using System;
using System.Collections.Generic;

namespace Models;

public partial class Topping
{
    public int ToppingId { get; set; }

    public string ToppingName { get; set; } = null!;

    public decimal Price { get; set; }

    public bool IsAvailable { get; set; }

    public virtual ICollection<CartItemTopping> CartItemToppings { get; set; } = new List<CartItemTopping>();

    public virtual ICollection<OrderItemTopping> OrderItemToppings { get; set; } = new List<OrderItemTopping>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
