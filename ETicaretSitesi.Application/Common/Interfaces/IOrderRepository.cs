using ETicaretSitesi.Domain.Entities.Order;

namespace ETicaretSitesi.Application.Common.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<Order?> GetByOrderNumberAsync(string orderNumber);
        Task<List<Order>> GetByUserIdAsync(Guid userId);
        Task<List<Order>> GetByUserIdPagedAsync(Guid userId, int pageNumber, int pageSize);
        Task<List<Order>> GetByStatusAsync(OrderStatus status);
        Task<List<Order>> GetPendingOrdersAsync();
        Task<Order?> GetWithItemsAsync(Guid orderId);
    }
}
