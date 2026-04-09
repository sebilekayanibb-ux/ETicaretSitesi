namespace ETicaretSitesi.Application.Common.Dtos.Orders
{
    // Sipariş oluşturmak için gereken minimal bilgi (POST /orders)
    public class CreateOrderDto
    {
        public Guid UserId { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public string? BillingAddress { get; set; }
        public string? PaymentMethod { get; set; }
        public string? Notes { get; set; }
        
        // Sipariş ürünleri
        public List<CreateOrderItemDto> Items { get; set; } = new();
        
        // Fiyatlandırma (frontend'den gelirse, aksi takdirde backend hesaplar)
        public decimal ShippingCost { get; set; } = 0;
        public decimal DiscountAmount { get; set; } = 0;
        public decimal CODServiceFee { get; set; } = 0;
    }

    // Sipariş oluştururken her ürün için
    public class CreateOrderItemDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductColor { get; set; } = string.Empty;
        public string ProductSize { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
