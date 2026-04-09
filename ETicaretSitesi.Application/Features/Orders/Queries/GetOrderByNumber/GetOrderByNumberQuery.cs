using ETicaretSitesi.Application.Common.Dtos.Orders;
using MediatR;

namespace ETicaretSitesi.Application.Features.Orders.Queries.GetOrderByNumber
{
    public record GetOrderByNumberQuery(string OrderNumber) : IRequest<OrderDto?>;
}
