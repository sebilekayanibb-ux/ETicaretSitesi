using MediatR;

namespace ETicaretSitesi.Application.Features.Products.Commands.CreateProduct
{
    public record CreateProductCommand(
    string Name,
    decimal Price,
    int Stock,
    Guid CategoryId,
    string Color,
    string Size) : IRequest<Guid>; // Geriye yeni oluşan ID'yi döner
}
