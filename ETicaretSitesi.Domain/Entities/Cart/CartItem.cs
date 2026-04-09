namespace ETicaretSitesi.Domain.Entities.Cart
{
    // Müşterinin sepetine eklediği ürün sepet anlık takibi
    // Mutable: Fiyat ve miktar değişebilir (canlı güncellemeler)
    public class CartItem
    {
        public Guid Id { get; private set; }
        public Guid CartId { get; private set; }
        public Guid ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; } //Birim Fiyat (canlı güncelleme için)
        public DateTime AddedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private CartItem() { }

        public CartItem(Guid cartId, Guid productId, int quantity, decimal unitPrice)
        {
            if (quantity <= 0)
                throw new ArgumentException("Miktar 0'dan büyük olmalıdır.", nameof(quantity));
            if (unitPrice < 0)
                throw new ArgumentException("Birim fiyat negatif olamaz.", nameof(unitPrice));

            Id = Guid.NewGuid();
            CartId = cartId;
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
            AddedAt = DateTime.UtcNow;
            UpdatedAt = null;
        }

        public void UpdateQuantity(int newQuantity)
        {
            if (newQuantity <= 0)
                throw new ArgumentException("Miktar 0'dan büyük olmalıdır.", nameof(newQuantity));

            Quantity = newQuantity;
            UpdatedAt = DateTime.UtcNow;
        }

        // Canlı fiyat güncellemesi - ürün fiyatı değişirse güncel tutar gösterir
        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice < 0)
                throw new ArgumentException("Fiyat negatif olamaz.", nameof(newPrice));

            UnitPrice = newPrice;
            UpdatedAt = DateTime.UtcNow;
        }

        public decimal GetSubtotal() => UnitPrice * Quantity;
    }
}
