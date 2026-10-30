using System.Collections.Generic;

namespace Models.DTO
{
    public class AddToCartDto
    {
        public int ProductId { get; set; }
        public int VariantId { get; set; }
        public int Quantity { get; set; } = 1;
        public byte SugarLevel { get; set; } = 100;
        public byte IceLevel { get; set; } = 100;
        public string? Note { get; set; }
        public List<int> ToppingIds { get; set; } = new();
    }
}
