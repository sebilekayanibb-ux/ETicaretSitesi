using MediatR;

namespace ETicaretSitesi.Application.Features.Products.Commands.DeleteProduct
{
    public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, Unit>
    {
        // Repository enjekte edilecek
        // private readonly IProductRepository _repository;

        public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            // 1. Database'den ürün bulunur
            // var product = await _repository.GetByIdAsync(request.Id);
            // if (product == null)
            //     throw new Exception("Ürün bulunamadı.");

            // 2. Ürün silinir
            // await _repository.DeleteAsync(product);

            return Unit.Value; // Void işlem
        }
    }
}
