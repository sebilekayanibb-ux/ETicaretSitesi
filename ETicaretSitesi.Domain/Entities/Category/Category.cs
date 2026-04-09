namespace ETicaretSitesi.Domain.Entities.Category
{
    /// <summary>
    /// Ürün Kategorisi - Domain Entity
    /// </summary>
    public class Category
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string? Description { get; private set; }
        public Guid? ParentCategoryId { get; private set; } // Alt kategoriler için
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        // DDD: Constructor üzerinden nesne yaratma
        public Category(string name, string? description = null, Guid? parentCategoryId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Kategori adı boş olamaz.");

            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            ParentCategoryId = parentCategoryId;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = null;
        }

        // İş kuralı: Kategori güncelle
        public void Update(string name, string? description, Guid? parentCategoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Kategori adı boş olamaz.");

            Name = name;
            Description = description;
            ParentCategoryId = parentCategoryId;
            UpdatedAt = DateTime.UtcNow;
        }

        // İş kuralı: Kategoriyi deaktif et
        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        // İş kuralı: Kategoriyi aktif et
        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        // İş kuralı: Adını güncelle
        public void UpdateName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Kategori adı boş olamaz.");

            Name = newName;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
