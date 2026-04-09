using ETicaretSitesi.Application.Common.Interfaces;
using ETicaretSitesi.Domain.Entities.Category;
using Microsoft.EntityFrameworkCore;

namespace ETicaretSitesi.Infrastructure.Persistence.Repositories
{
    /// Category Repository Implementation
    /// Application katmanında tanımlanan ICategoryRepository interfaceini implement eder. 
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Category>> GetByNameAsync(string name)
        {
            return await _dbSet
                .Where(c => c.Name == name)
                .ToListAsync();
        }

        public async Task<List<Category>> GetActiveAsync()
        {
            return await _dbSet
                .Where(c => c.IsActive)
                .ToListAsync();
        }

        public async Task<List<Category>> GetActivePagedAsync(int pageNumber, int pageSize)
        {
            return await _dbSet
                .Where(c => c.IsActive)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<Category>> GetByParentIdAsync(Guid parentCategoryId)
        {
            return await _dbSet
                .Where(c => c.ParentCategoryId == parentCategoryId)
                .ToListAsync();
        }

        public async Task<List<Category>> GetRootCategoriesAsync()
        {
            return await _dbSet
                .Where(c => c.ParentCategoryId == null)
                .ToListAsync();
        }

        public async Task<bool> IsCategoryNameUniqueAsync(string name, Guid? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return !await _dbSet
                    .Where(c => c.Name == name && c.Id != excludeId.Value)
                    .AnyAsync();
            }

            return !await _dbSet
                .Where(c => c.Name == name)
                .AnyAsync();
        }

        public async Task<int> GetActiveCountAsync()
        {
            return await _dbSet
                .Where(c => c.IsActive)
                .CountAsync();
        }
    }
}
