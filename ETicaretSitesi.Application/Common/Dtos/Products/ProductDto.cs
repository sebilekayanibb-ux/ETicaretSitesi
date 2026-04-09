namespace ETicaretSitesi.Application.Common.Dtos.Products
{
    /// Ürün bilgilerini API'ye döner (Tüm detaylarla)
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public Guid CategoryId { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsAvailable => Stock > 0;
        public bool IsInStock => Stock > 0;
    }
}
