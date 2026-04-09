namespace ETicaretSitesi.Application.Common.Interfaces
{
    /// <summary>
    /// Generic Repository Interface - Tüm entities için base operations
    /// </summary>
    public interface IRepository<TEntity> where TEntity : class
    {
        // Read Operations
        Task<TEntity?> GetByIdAsync(Guid id);
        Task<List<TEntity>> GetAllAsync();
        Task<List<TEntity>> GetPagedAsync(int pageNumber, int pageSize);
        Task<int> GetCountAsync();
        
        // Create Operations
        Task AddAsync(TEntity entity);
        Task AddRangeAsync(IEnumerable<TEntity> entities);
        
        // Update Operations
        Task UpdateAsync(TEntity entity);
        Task UpdateRangeAsync(IEnumerable<TEntity> entities);
        
        // Delete Operations
        Task DeleteAsync(TEntity entity);
        Task DeleteRangeAsync(IEnumerable<TEntity> entities);
        Task DeleteByIdAsync(Guid id);
        
        // Existence Check
        Task<bool> ExistsAsync(Guid id);
    }
}
