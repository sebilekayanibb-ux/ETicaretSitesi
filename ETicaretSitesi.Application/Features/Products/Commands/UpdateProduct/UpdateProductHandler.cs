using ETicaretSitesi.Domain.Entities.Product;
using MediatR;

namespace ETicaretSitesi.Application.Features.Products.Commands.UpdateProduct
{
    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, Unit>
    {
        // Repository enjekte edilecek
        // private readonly IProductRepository _repository;

        public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            // 1. Database'den mevcut ürün bulunur
            // var product = await _repository.GetByIdAsync(request.Id);
            // if (product == null)
            //     throw new Exception("Ürün bulunamadı.");

            // 2. Ürün Domain Entity üzerinde güncellenir
            // DDD: Update metodları aracılığıyla iş kuralları korunur
            // product.Update(request.Name, request.Price, request.Stock, request.CategoryId, request.Color, request.Size);

            // 3. Güncellenmiş ürün kaydedilir
            // await _repository.UpdateAsync(product);

            return Unit.Value; // Void işlem
        }
    }
}
