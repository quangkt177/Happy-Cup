using System;
using System.Collections.Generic;
using System.Linq;

namespace Models.DTO
{
    public class CartDto
    {
        public int CartId { get; set; }
        public int? UserId { get; set; }
        public Guid? GuestToken { get; set; }
        public List<CartItemDto> Items { get; set; } = new();

        public int TotalItems => Items.Sum(i => i.Quantity);
        public decimal SubTotal => Items.Sum(i => i.TotalPrice);
        public decimal ShippingFee => (SubTotal >= 99000 || SubTotal == 0) ? 0 : 15000;
        public decimal TotalAmount => SubTotal + ShippingFee;
    }

    public class CartItemDto
    {
        public int CartItemId { get; set; }
        public int VariantId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string SizeCode { get; set; } = "M";
        public decimal VariantPrice { get; set; }
        public byte SugarLevel { get; set; } = 100;
        public byte IceLevel { get; set; } = 100;
        public string? Note { get; set; }
        public int Quantity { get; set; } = 1;
        public List<CartItemToppingDto> Toppings { get; set; } = new();

        public decimal UnitPrice => VariantPrice + Toppings.Sum(t => t.Price * t.Quantity);
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class CartItemToppingDto
    {
        public int ToppingId { get; set; }
        public string ToppingName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
