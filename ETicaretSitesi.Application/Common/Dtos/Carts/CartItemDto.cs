namespace ETicaretSitesi.Application.Common.Dtos.Carts
{
    // Sepet öğesi detayları (Cart içinde nested)
    public class CartItemDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTime AddedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public decimal Subtotal => UnitPrice * Quantity;
    }
}
