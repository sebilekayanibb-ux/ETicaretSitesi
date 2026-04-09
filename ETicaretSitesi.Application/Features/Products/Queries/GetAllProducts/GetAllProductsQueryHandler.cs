using MediatR;
using ETicaretSitesi.Application.Common.Dtos.Products;

namespace ETicaretSitesi.Application.Features.Products.Queries.GetAllProducts
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, GetAllProductsQueryResponse>
    {
        // Repository enjekte edilecek
        // private readonly IProductRepository _repository;
        // private readonly IMapper _mapper;

        public async Task<GetAllProductsQueryResponse> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            // 1. Toplam ürün sayısı
            // var totalCount = await _repository.GetCountAsync();

            // 2. Sayfalı ve sıralı ürünler getirilir
            // var products = await _repository.GetPagedAsync(
            //     pageNumber: request.PageNumber,
            //     pageSize: request.PageSize,
            //     sortBy: request.SortBy,
            //     isDescending: request.IsDescending);

            // 3. DTO'ya map edilir
            // var items = _mapper.Map<List<ProductDto>>(products);

            // 4. Response oluşturulur
            return new GetAllProductsQueryResponse
            {
                Items = new(), // mapped items buraya gelecek
                TotalCount = 0, // totalCount buraya gelecek
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
