using MediatR;

namespace ETicaretSitesi.Application.Features.Orders.Commands.CancelOrder
{
    public record CancelOrderCommand(Guid OrderId) : IRequest<bool>;
}
