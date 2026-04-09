using MediatR;
using ETicaretSitesi.Application.Common.Dtos.Products;

namespace ETicaretSitesi.Application.Features.Products.Queries.GetProductsByCategory
{
    public class GetProductsByCategoryQueryHandler : IRequestHandler<GetProductsByCategoryQuery, GetProductsByCategoryQueryResponse>
    {
        // Repository enjekte edilecek
        // private readonly IProductRepository _repository;
        // private readonly IMapper _mapper;

        public async Task<GetProductsByCategoryQueryResponse> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
        {
            // 1. Kategoriye ait toplam ürün sayısı
            // var totalCount = await _repository.GetCountByCategoryAsync(request.CategoryId);

            // 2. Kategoriye ait sayfalı ve sıralı ürünler getirilir
            // var products = await _repository.GetPagedByCategoryAsync(
            //     categoryId: request.CategoryId,
            //     pageNumber: request.PageNumber,
            //     pageSize: request.PageSize,
            //     sortBy: request.SortBy,
            //     isDescending: request.IsDescending);

            // 3. DTO'ya map edilir
            // var items = _mapper.Map<List<ProductDto>>(products);

            // 4. Response oluşturulur
            return new GetProductsByCategoryQueryResponse
            {
                CategoryId = request.CategoryId,
                Items = new(), // mapped items buraya gelecek
                TotalCount = 0, // totalCount buraya gelecek
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
