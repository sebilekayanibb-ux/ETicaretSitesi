namespace ETicaretSitesi.Domain.Entities.Order
{
    // Sipariş ürünü (Immutable Snapshot)
    // Satın alındığı anki ürün bilgisini dondurur
    // Sonradan ürün değişse bile bu verilerin kopya zaman kapsülü görevi görür
    public class OrderItem
    {
        public Guid Id { get; private set; }
        public Guid OrderId { get; private set; }
        public Guid ProductId { get; private set; }

        // Satın alındığı anki ürün bilgileri (değiştirilemez)
        public string ProductName { get; private set; } = string.Empty;
        public string ProductColor { get; private set; } = string.Empty;
        public string ProductSize { get; private set; } = string.Empty;
        public decimal UnitPrice { get; private set; }
        public int Quantity { get; private set; }

        private OrderItem() { }

        public OrderItem(
            Guid orderId,
            Guid productId,
            string productName,
            string productColor,
            string productSize,
            decimal unitPrice,
            int quantity)
        {
            if (orderId == Guid.Empty)
                throw new ArgumentException("Sipariş ID boş olamaz.", nameof(orderId));

            if (productId == Guid.Empty)
                throw new ArgumentException("Ürün ID boş olamaz.", nameof(productId));
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Ürün adı boş olamaz.", nameof(productName));
            if (string.IsNullOrWhiteSpace(productColor))
                throw new ArgumentException("Ürün rengi boş olamaz.", nameof(productColor));
            if (string.IsNullOrWhiteSpace(productSize))
                throw new ArgumentException("Ürün boyutu boş olamaz.", nameof(productSize));
            if (unitPrice < 0)
                throw new ArgumentException("Birim fiyat negatif olamaz.", nameof(unitPrice));
            if (quantity <= 0)
                throw new ArgumentException("Miktar 0'dan büyük olmalıdır.", nameof(quantity));

            Id = Guid.NewGuid();
            OrderId = orderId;
            ProductId = productId;
            ProductName = productName;
            ProductColor = productColor;
            ProductSize = productSize;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }

        public decimal GetSubtotal() => UnitPrice * Quantity;
    }
}
