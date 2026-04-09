using ETicaretSitesi.Application.Common.Dtos.Carts;
using MediatR;

namespace ETicaretSitesi.Application.Features.Carts.Queries.GetCart
{
    public record GetCartQuery(Guid CartId) : IRequest<CartDto?>;
}
