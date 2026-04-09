using ETicaretSitesi.Application.Common.Dtos.Carts;
using ETicaretSitesi.Domain.Entities.Cart;
using MediatR;

namespace ETicaretSitesi.Application.Features.Carts.Queries.GetUserCart
{
    public record GetUserCartQuery(CartOwnerType OwnerType, Guid OwnerId) : IRequest<CartDto>;
}
