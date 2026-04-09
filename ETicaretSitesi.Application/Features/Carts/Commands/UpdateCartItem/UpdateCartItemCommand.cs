using MediatR;

namespace ETicaretSitesi.Application.Features.Carts.Commands.UpdateCartItem
{
    public record UpdateCartItemCommand(
        Guid CartId,
        Guid CartItemId,
        int NewQuantity) : IRequest<bool>;
}
