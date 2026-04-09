using ETicaretSitesi.Application.Common.Interfaces;
using ETicaretSitesi.Domain.Entities.Cart;
using Microsoft.EntityFrameworkCore;

namespace ETicaretSitesi.Infrastructure.Persistence.Repositories
{
    public class CartRepository : Repository<Cart>, ICartRepository
    {
        public CartRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Cart?> GetByOwnerAsync(CartOwnerType ownerType, Guid ownerId)
        {
            return await _dbSet
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.OwnerType == ownerType && c.OwnerId == ownerId);
        }

        public async Task<Cart?> GetWithItemsAsync(Guid cartId)
        {
            return await _dbSet
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.Id == cartId);
        }

        public async Task<bool> CartExistsAsync(CartOwnerType ownerType, Guid ownerId)
        {
            return await _dbSet
                .AnyAsync(c => c.OwnerType == ownerType && c.OwnerId == ownerId);
        }
    }
}
