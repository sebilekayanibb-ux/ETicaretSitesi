using ETicaretSitesi.Application.Common.Dtos.Orders;
using MediatR;

namespace ETicaretSitesi.Application.Features.Orders.Queries.GetOrderById
{
    public record GetOrderByIdQuery(Guid OrderId) : IRequest<OrderDto?>;
}
