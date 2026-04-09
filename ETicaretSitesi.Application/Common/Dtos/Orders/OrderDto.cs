namespace ETicaretSitesi.Application.Common.Dtos.Orders
{
    // Tam sipariş detayları (GET /orders/{id})
    public class OrderDto
    {
        public Guid Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string Status { get; set; } = string.Empty; // Türkçe durum adı
        
        // Fiyat Bilgileri
        public decimal SubtotalAmount { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal CODServiceFee { get; set; }
        public decimal TotalAmount { get; set; }
        
        // Adres ve Ödeme
        public string? ShippingAddress { get; set; }
        public string? BillingAddress { get; set; }
        public string? PaymentMethod { get; set; }
        
        // Satıcı ve Kargo
        public string? VendorName { get; set; }
        public string? TrackingNumber { get; set; }
        public string? ShippingCarrier { get; set; }
        public DateTime? EstimatedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        
        // Sipariş Ürünleri ve Diğer
        public List<OrderItemDto> Items { get; set; } = new();
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
