using ETicaretSitesi.Domain.Entities.Cart;
using MediatR;

namespace ETicaretSitesi.Application.Features.Carts.Commands.AddToCart
{
    public record AddToCartCommand(
        CartOwnerType OwnerType,
        Guid OwnerId,
        Guid ProductId,
        int Quantity,
        decimal UnitPrice) : IRequest<Guid>;
}
