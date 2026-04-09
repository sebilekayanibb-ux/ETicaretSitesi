using Microsoft.EntityFrameworkCore;
using ETicaretSitesi.Domain.Entities.Product;
using ETicaretSitesi.Application.Common.Interfaces;

namespace ETicaretSitesi.Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Product Repository Implementation
    /// </summary>
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Product>> GetByCategoryIdAsync(Guid categoryId)
        {
            return await _dbSet
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task<List<Product>> GetByCategoryIdPagedAsync(Guid categoryId, int pageNumber, int pageSize)
        {
            return await _dbSet
                .Where(p => p.CategoryId == categoryId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetCountByCategoryAsync(Guid categoryId)
        {
            return await _dbSet
                .Where(p => p.CategoryId == categoryId)
                .CountAsync();
        }

        public async Task<List<Product>> GetByNameAsync(string name)
        {
            return await _dbSet
                .Where(p => p.Name == name)
                .ToListAsync();
        }

        public async Task<List<Product>> SearchAsync(string searchTerm)
        {
            return await _dbSet
                .Where(p => p.Name.Contains(searchTerm) || 
                            p.Color.Contains(searchTerm) || 
                            p.Size.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task<List<Product>> GetInStockAsync()
        {
            return await _dbSet
                .Where(p => p.Stock > 0)
                .ToListAsync();
        }

        public async Task<List<Product>> GetInStockPagedAsync(int pageNumber, int pageSize)
        {
            return await _dbSet
                .Where(p => p.Stock > 0)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
