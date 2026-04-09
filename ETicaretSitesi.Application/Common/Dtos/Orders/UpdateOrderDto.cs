namespace ETicaretSitesi.Application.Common.Dtos.Orders
{
    // Sipariş durumunu güncelle (PUT /orders/{id}/status)
    public class UpdateOrderStatusDto
    {
        public int NewStatus { get; set; } // OrderStatus enum değeri
    }

    // Kargo bilgisi ekle (PUT /orders/{id}/shipping)
    public class SetShippingInfoDto
    {
        public string TrackingNumber { get; set; } = string.Empty;
        public string ShippingCarrier { get; set; } = string.Empty;
        public DateTime? EstimatedDeliveryDate { get; set; }
    }

    // Teslimat tarihini kaydet (PUT /orders/{id}/delivered)
    public class SetDeliveryDateDto
    {
        public DateTime DeliveryDate { get; set; }
    }

    // Fiyatlandırma bilgisi güncelle (PUT /orders/{id}/pricing)
    public class SetPricingInfoDto
    {
        public decimal ShippingCost { get; set; } = 0;
        public decimal DiscountAmount { get; set; } = 0;
        public decimal CODServiceFee { get; set; } = 0;
    }
}
