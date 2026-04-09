using Microsoft.EntityFrameworkCore.Storage;
using ETicaretSitesi.Application.Common.Interfaces;

namespace ETicaretSitesi.Infrastructure.Persistence
{
    /// <summary>
    /// Unit of Work Implementation - Transaction yönetimi ve Repository yönetimi
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction? _transaction;

        private IProductRepository? _productRepository;
        private ICategoryRepository? _categoryRepository;
        private IOrderRepository? _orderRepository;
        private ICartRepository? _cartRepository;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IProductRepository ProductRepository => 
            _productRepository ??= new Repositories.ProductRepository(_context);

        public ICategoryRepository CategoryRepository => 
            _categoryRepository ??= new Repositories.CategoryRepository(_context);

        public IOrderRepository OrderRepository =>
            _orderRepository ??= new Repositories.OrderRepository(_context);

        public ICartRepository CartRepository =>
            _cartRepository ??= new Repositories.CartRepository(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                await SaveChangesAsync();
                if (_transaction != null)
                {
                    await _transaction.CommitAsync();
                }
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public async Task RollbackTransactionAsync()
        {
            try
            {
                if (_transaction != null)
                {
                    await _transaction.RollbackAsync();
                }
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
            }
            await _context.DisposeAsync();
        }
    }
}
