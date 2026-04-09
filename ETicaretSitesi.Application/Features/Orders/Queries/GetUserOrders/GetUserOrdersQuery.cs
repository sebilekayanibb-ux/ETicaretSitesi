using ETicaretSitesi.Application.Common.Dtos.Orders;
using MediatR;

namespace ETicaretSitesi.Application.Features.Orders.Queries.GetUserOrders
{
    public record GetUserOrdersQuery(
        Guid UserId,
        int PageNumber = 1,
        int PageSize = 10) : IRequest<List<OrderDto>>;
}
