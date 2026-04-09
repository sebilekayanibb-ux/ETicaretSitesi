using ETicaretSitesi.Domain.Entities.Cart;

namespace ETicaretSitesi.Application.Common.Interfaces
{
    public interface ICartRepository : IRepository<Cart>
    {
        Task<Cart?> GetByOwnerAsync(CartOwnerType ownerType, Guid ownerId);
        Task<Cart?> GetWithItemsAsync(Guid cartId);
        Task<bool> CartExistsAsync(CartOwnerType ownerType, Guid ownerId);
    }
}
