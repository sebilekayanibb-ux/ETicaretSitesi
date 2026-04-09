using ETicaretSitesi.Domain.Entities.Product;
using MediatR;

namespace ETicaretSitesi.Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        // Repository enjekte edilecek
        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            // 1. Command'den gelen verilerle temiz bir Domain Entity oluşturulur
            var product = new Product(request.Name, request.Price, request.Stock, request.CategoryId, request.Color, request.Size);

            // 2. Repository üzerinden veritabanına eklenir
            return product.Id;
        }
    }
}
