using MediatR;

namespace ETicaretSitesi.Application.Features.Carts.Commands.ClearCart
{
    public record ClearCartCommand(Guid CartId) : IRequest<bool>;
}
