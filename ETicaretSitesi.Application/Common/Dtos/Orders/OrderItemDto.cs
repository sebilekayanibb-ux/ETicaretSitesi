namespace ETicaretSitesi.Application.Common.Dtos.Orders
{
    // Sipariş öğesi detayları (Order içinde nested)
    public class OrderItemDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductColor { get; set; } = string.Empty;
        public string ProductSize { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal => UnitPrice * Quantity;
    }
}
