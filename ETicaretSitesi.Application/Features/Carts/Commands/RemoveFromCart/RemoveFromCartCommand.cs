using MediatR;

namespace ETicaretSitesi.Application.Features.Carts.Commands.RemoveFromCart
{
    public record RemoveFromCartCommand(
        Guid CartId,
        Guid CartItemId) : IRequest<bool>;
}
