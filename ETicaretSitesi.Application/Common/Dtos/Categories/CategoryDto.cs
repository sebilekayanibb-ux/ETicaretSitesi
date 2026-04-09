namespace ETicaretSitesi.Application.Common.Dtos.Categories
{
    /// Kategori bilgilerini API'ye döner (Tüm detaylarla)
    public class CategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public Guid? ParentCategoryId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
