using MediatR;
using ETicaretSitesi.Application.Common.Dtos.Products;

namespace ETicaretSitesi.Application.Features.Products.Queries.GetProductById
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
    {
        // Repository enjekte edilecek
        // private readonly IProductRepository _repository;
        // private readonly IMapper _mapper;

        public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            // 1. Repository'den ürün getirilir
            // var product = await _repository.GetByIdAsync(request.Id);
            // if (product == null)
            //     throw new Exception("Ürün bulunamadı.");

            // 2. DTO'ya map edilir
            // return _mapper.Map<ProductDto>(product);

            return null;
        }
    }
}
