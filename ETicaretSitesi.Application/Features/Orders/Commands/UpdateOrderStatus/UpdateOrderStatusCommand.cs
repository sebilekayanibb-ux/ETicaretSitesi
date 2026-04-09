using MediatR;

namespace ETicaretSitesi.Application.Features.Orders.Commands.UpdateOrderStatus
{
    public record UpdateOrderStatusCommand(
        Guid OrderId,
        int NewStatusValue) : IRequest<bool>;
}
