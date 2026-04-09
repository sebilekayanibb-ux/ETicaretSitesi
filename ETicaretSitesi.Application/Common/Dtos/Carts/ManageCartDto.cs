namespace ETicaretSitesi.Application.Common.Dtos.Carts
{
    // Sepete ürün ekle (POST /cart/items)
    public class AddToCartDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    // Sepet öğesinin miktarını güncelle (PUT /cart/items/{itemId})
    public class UpdateCartItemDto
    {
        public int NewQuantity { get; set; }
    }

    // Sepet öğesi sil (DELETE /cart/items/{itemId})
    public class RemoveCartItemDto
    {
        // Body gerekli değil, URL'den itemId gelir
    }
}
