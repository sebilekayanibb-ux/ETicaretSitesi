using MediatR;

namespace ETicaretSitesi.Application.Features.Products.Commands.UpdateProduct
{
    public record UpdateProductCommand(
        Guid Id,
        string Name,
        decimal Price,
        int Stock,
        Guid CategoryId,
        string Color,
        string Size) : IRequest<Unit>; // Void işlem, Unit döner
}
