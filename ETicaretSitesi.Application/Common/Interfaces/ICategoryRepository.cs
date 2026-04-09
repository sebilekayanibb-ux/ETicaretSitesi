using ETicaretSitesi.Domain.Entities.Category;

namespace ETicaretSitesi.Application.Common.Interfaces
{
    /// SÖZLEŞMELER ınterface TANIMLANIR.
    /// Category Repository Interface - Category özel operasyonları
    public interface ICategoryRepository : IRepository<Category>
    {
        // Category özel metodlar
        Task<List<Category>> GetByNameAsync(string name);
        Task<List<Category>> GetActiveAsync();
        Task<List<Category>> GetActivePagedAsync(int pageNumber, int pageSize);
        Task<List<Category>> GetByParentIdAsync(Guid parentCategoryId);
        Task<List<Category>> GetRootCategoriesAsync(); // ParentCategoryId == null
        Task<bool> IsCategoryNameUniqueAsync(string name, Guid? excludeId = null);
        Task<int> GetActiveCountAsync();
    }
}
