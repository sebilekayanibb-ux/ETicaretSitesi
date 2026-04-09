using ETicaretSitesi.Domain.Entities.Cart;

namespace ETicaretSitesi.Application.Common.Dtos.Carts
{
    // Tam sepet detayları (GET /cart)
    public class CartDto
    {
        public Guid Id { get; set; }
        public CartOwnerType OwnerType { get; set; }
        public Guid OwnerId { get; set; }
        public List<CartItemDto> Items { get; set; } = new();
        public int TotalItems => Items.Sum(x => x.Quantity);
        public decimal TotalPrice => Items.Sum(x => x.Subtotal);
        public bool IsEmpty => !Items.Any();
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
