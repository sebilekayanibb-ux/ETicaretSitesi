namespace ETicaretSitesi.Domain.Entities.Cart
{
    // Müşterinin alışveriş sepeti (Aggregate Root)
    // CartItem koleksiyonunu yönetir
    public class Cart
    {
        public Guid Id { get; private set; }
        public CartOwnerType OwnerType { get; private set; }
        public Guid OwnerId { get; private set; }
        public List<CartItem> CartItems { get; private set; } = new();
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private Cart() { }

        public Cart(CartOwnerType ownerType, Guid ownerId)
        {
            if (ownerId == Guid.Empty)
                throw new ArgumentException("Sahip ID boş olamaz.", nameof(ownerId));

            Id = Guid.NewGuid();
            OwnerType = ownerType;
            OwnerId = ownerId;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = null;
        }

        public void AddItem(CartItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Sepet öğesi boş olamaz.");

            if (item.CartId != Id)
                throw new InvalidOperationException("Bu öğe bu sepete ait değildir.");

            // Aynı ürün varsa miktarı artır, yoksa yeni öğe ekle
            var existingItem = CartItems.FirstOrDefault(ci => ci.ProductId == item.ProductId);
            if (existingItem != null)
            {
                existingItem.UpdateQuantity(existingItem.Quantity + item.Quantity);
            }
            else
            {
                CartItems.Add(item);
            }

            UpdatedAt = DateTime.UtcNow;
        }

        public void RemoveItem(Guid cartItemId)
        {
            if (cartItemId == Guid.Empty)
                throw new ArgumentException("Sepet öğesi ID'si boş olamaz.", nameof(cartItemId));

            var item = CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (item != null)
            {
                CartItems.Remove(item);
                UpdatedAt = DateTime.UtcNow;
            }
        }

        public void UpdateItemQuantity(Guid cartItemId, int newQuantity)
        {
            if (cartItemId == Guid.Empty)
                throw new ArgumentException("Sepet öğesi ID'si boş olamaz.", nameof(cartItemId));

            var item = CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (item == null)
                throw new InvalidOperationException("Sepet öğesi bu sepette bulunamadı.");

            item.UpdateQuantity(newQuantity);
            UpdatedAt = DateTime.UtcNow;
        }

        public void Clear()
        {
            CartItems.Clear();
            UpdatedAt = DateTime.UtcNow;
        }

        public bool IsEmpty => !CartItems.Any();

        public int GetTotalItems() => CartItems.Sum(ci => ci.Quantity);

        public decimal GetTotal() => CartItems.Sum(ci => ci.GetSubtotal());
    }
}
