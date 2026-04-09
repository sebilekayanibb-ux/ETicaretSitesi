using ETicaretSitesi.Domain.Entities.Product;

namespace ETicaretSitesi.Application.Common.Interfaces
{
    /// Product Repository Interface - Product özel operasyonları
    public interface IProductRepository : IRepository<Product>
    {
        // Product özel metodlar
        Task<List<Product>> GetByCategoryIdAsync(Guid categoryId);
        Task<List<Product>> GetByCategoryIdPagedAsync(Guid categoryId, int pageNumber, int pageSize);
        Task<int> GetCountByCategoryAsync(Guid categoryId);
        Task<List<Product>> GetByNameAsync(string name);
        Task<List<Product>> SearchAsync(string searchTerm);
        Task<List<Product>> GetInStockAsync();
        Task<List<Product>> GetInStockPagedAsync(int pageNumber, int pageSize);
    }
}
