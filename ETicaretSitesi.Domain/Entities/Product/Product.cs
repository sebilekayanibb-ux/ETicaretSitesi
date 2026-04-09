namespace ETicaretSitesi.Domain.Entities.Product
{

    public class Product
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
        public Guid CategoryId { get; private set; }
        public string Color { get; private set; }
        public string Size { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        // DDD: Constructor üzerinden nesne yaratma
        public Product(string name, decimal price, int stock, Guid categoryId, string color, string size)
        {
            Id = Guid.NewGuid();
            Name = name;
            Price = price;
            Stock = stock;
            CategoryId = categoryId;
            Color = color;
            Size = size;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = null;
        }

        // İş kuralı: Fiyat güncelleme sadece bu metodla yapılabilir
        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice <= 0) throw new ArgumentException("Fiyat sıfırdan büyük olmalıdır.");
            Price = newPrice;
            UpdatedAt = DateTime.UtcNow;
        }

        // İş kuralı: Tüm ürün bilgilerini güncelle
        public void Update(string name, decimal price, int stock, Guid categoryId, string color, string size)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Ürün adı boş olamaz.");
            if (price <= 0) throw new ArgumentException("Fiyat sıfırdan büyük olmalıdır.");
            if (stock < 0) throw new ArgumentException("Stok negatif olamaz.");
            if (categoryId == Guid.Empty) throw new ArgumentException("Kategori geçersizdir.");
            if (string.IsNullOrWhiteSpace(color)) throw new ArgumentException("Renk boş olamaz.");
            if (string.IsNullOrWhiteSpace(size)) throw new ArgumentException("Beden boş olamaz.");

            Name = name;
            Price = price;
            Stock = stock;
            CategoryId = categoryId;
            Color = color;
            Size = size;
            UpdatedAt = DateTime.UtcNow;
        }

        // İş kuralı: Stok azalt (sipariş verildiğinde)
        public void DecreaseStock(int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Miktar sıfırdan büyük olmalıdır.");
            if (Stock < quantity) throw new ArgumentException("Yeterli stok yok.");
            Stock -= quantity;
        }

        // İş kuralı: Stok artır (iade veya restock)
        public void IncreaseStock(int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Miktar sıfırdan büyük olmalıdır.");
            Stock += quantity;
        }
    }
}
