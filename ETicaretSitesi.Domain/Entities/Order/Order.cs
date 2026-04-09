namespace ETicaretSitesi.Domain.Entities.Order
{
    // Müþteri sipariþi (Aggregate Root)
    // Sipariþ yaþam döngüsü ve iþ kurallarýný yönetir
    public class Order
    {
        public Guid Id { get; private set; }
        public string OrderNumber { get; private set; } = string.Empty;
        public Guid UserId { get; private set; }
        public List<OrderItem> OrderItems { get; private set; } = new();
        public OrderStatus Status { get; private set; }

        public decimal SubtotalAmount { get; private set; } // Ara Toplam (indirimsiz)
        public decimal TotalAmount { get; private set; } // Toplam (tüm ücretler ve indirimlerle)
        public decimal ShippingCost { get; private set; } // Kargo Ücreti
        public decimal DiscountAmount { get; private set; } // Ýndirim Tutarý
        public decimal CODServiceFee { get; private set; } // Kapýda Ödeme Hizmet Ücreti

        public string? ShippingAddress { get; private set; } // Teslimat Adresi
        public string? BillingAddress { get; private set; } // Fatura Adresi
        public string? PaymentMethod { get; private set; } // Ödeme Yöntemi
        public string? VendorName { get; private set; } // Satýcý Adý

        public string? TrackingNumber { get; private set; } // Kargo Takip Numarasý
        public string? ShippingCarrier { get; private set; } // Kargo Þirketi
        public DateTime? EstimatedDeliveryDate { get; private set; } // Tahmini Teslim Tarihi
        public DateTime? ActualDeliveryDate { get; private set; } // Gerçek Teslim Tarihi

        public string? Notes { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private Order() { }

        public Order(Guid userId, string shippingAddress, string? billingAddress = null, string? paymentMethod = null, string? notes = null)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("Kullanýcý ID boþ olamaz.", nameof(userId));
            if (string.IsNullOrWhiteSpace(shippingAddress))
                throw new ArgumentException("Teslimat adresi boþ olamaz.", nameof(shippingAddress));

            Id = Guid.NewGuid();
            OrderNumber = GenerateOrderNumber();
            UserId = userId;
            ShippingAddress = shippingAddress;
            BillingAddress = billingAddress ?? shippingAddress;
            PaymentMethod = paymentMethod;
            Notes = notes;
            Status = OrderStatus.OrderReceived;
            SubtotalAmount = 0;
            TotalAmount = 0;
            ShippingCost = 0;
            DiscountAmount = 0;
            CODServiceFee = 0;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = null;
        }

        public void AddItem(OrderItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Sipariþ öðesi boþ olamaz.");
            if (item.OrderId != Id)
                throw new InvalidOperationException("Bu öðe bu sipariþ için deðildir.");
            if (Status != OrderStatus.OrderReceived)
                throw new InvalidOperationException("Sadece 'Sipariþiniz Alýndý' durumundayken öðe eklenebilir.");

            OrderItems.Add(item);
            CalculateTotalAmount();
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsPreparing()
        {
            if (Status != OrderStatus.OrderReceived)
                throw new InvalidOperationException("Sipariþ hazýrlamaya baþlatýlamaz. Mevcut durum: Sipariþiniz Alýndý");
            if (!OrderItems.Any())
                throw new InvalidOperationException("Öðeleri olmayan sipariþ iþlenemez.");

            Status = OrderStatus.BeingPrepared;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsPackaged()
        {
            if (Status != OrderStatus.BeingPrepared)
                throw new InvalidOperationException("Sipariþ paketlenemez. Mevcut durum: Hazýrlanýyor");

            Status = OrderStatus.Packaged;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsInShipment()
        {
            if (Status != OrderStatus.Packaged)
                throw new InvalidOperationException("Sipariþ kargoya verilemez. Mevcut durum: Paketlendi");

            Status = OrderStatus.InShipment;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsDelivered()
        {
            if (Status != OrderStatus.InShipment)
                throw new InvalidOperationException("Sipariþ teslimat alýnamaz. Mevcut durum: Kargoda");

            Status = OrderStatus.Delivered;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Delivered || Status == OrderStatus.Cancelled)
                throw new InvalidOperationException($"Sipariþ iptal edilemez. Mevcut durum: {GetStatusDisplayName(Status)}");

            Status = OrderStatus.Cancelled;
            UpdatedAt = DateTime.UtcNow;
        }

        public bool CanBeCancelled => Status != OrderStatus.Delivered && Status != OrderStatus.Cancelled;

        public int GetTotalItems() => OrderItems.Sum(oi => oi.Quantity);

        private static string GetStatusDisplayName(OrderStatus status) => status switch
        {
            OrderStatus.OrderReceived => "Sipariþiniz Alýndý",
            OrderStatus.BeingPrepared => "Hazýrlanýyor",
            OrderStatus.Packaged => "Paketlendi",
            OrderStatus.InShipment => "Kargoda",
            OrderStatus.Delivered => "Teslim Edildi",
            OrderStatus.Cancelled => "Ýptal Edildi",
            _ => "Bilinmeyen Durum"
        };

        private void CalculateTotalAmount()
        {
            SubtotalAmount = OrderItems.Sum(oi => oi.GetSubtotal());
            TotalAmount = SubtotalAmount + ShippingCost + CODServiceFee - DiscountAmount;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetShippingInfo(string trackingNumber, string shippingCarrier, DateTime? estimatedDeliveryDate = null)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber))
                throw new ArgumentException("Takip numarasý boþ olamaz.", nameof(trackingNumber));
            if (string.IsNullOrWhiteSpace(shippingCarrier))
                throw new ArgumentException("Kargo þirketi boþ olamaz.", nameof(shippingCarrier));

            TrackingNumber = trackingNumber;
            ShippingCarrier = shippingCarrier;
            EstimatedDeliveryDate = estimatedDeliveryDate;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetActualDeliveryDate(DateTime deliveryDate)
        {
            if (Status != OrderStatus.Delivered)
                throw new InvalidOperationException("Teslimat tarihi sadece 'Teslim Edildi' durumunda ayarlanabilir.");

            ActualDeliveryDate = deliveryDate;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetPricingInfo(decimal shippingCost = 0, decimal discountAmount = 0, decimal codServiceFee = 0)
        {
            if (shippingCost < 0)
                throw new ArgumentException("Kargo ücreti negatif olamaz.", nameof(shippingCost));
            if (discountAmount < 0)
                throw new ArgumentException("Ýndirim tutarý negatif olamaz.", nameof(discountAmount));
            if (codServiceFee < 0)
                throw new ArgumentException("COD hizmet ücreti negatif olamaz.", nameof(codServiceFee));

            ShippingCost = shippingCost;
            DiscountAmount = discountAmount;
            CODServiceFee = codServiceFee;
            CalculateTotalAmount();
        }

        private static string GenerateOrderNumber()
        {
            // Format: ORD-yyyyMMdd-xxxxxx
            return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().GetHashCode().ToString().Substring(0, 6).Replace("-", "")}";
        }
    }
}
