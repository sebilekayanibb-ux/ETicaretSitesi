using MediatR;
using ETicaretSitesi.Application.Common.Dtos.Categories;

namespace ETicaretSitesi.Application.Features.Categories.Queries.GetAllCategories
{
    public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, GetAllCategoriesQueryResponse>
    {
        // Repository enjekte edilecek
        // private readonly ICategoryRepository _repository;
        // private readonly IMapper _mapper;

        public async Task<GetAllCategoriesQueryResponse> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            // 1. Toplam kategori sayısı (OnlyActive'e göre)
            // var totalCount = await _repository.GetCountAsync(onlyActive: request.OnlyActive);

            // 2. Sayfalı ve sıralı kategoriler getirilir
            // var categories = await _repository.GetPagedAsync(
            //     pageNumber: request.PageNumber,
            //     pageSize: request.PageSize,
            //     onlyActive: request.OnlyActive,
            //     sortBy: request.SortBy,
            //     isDescending: request.IsDescending);

            // 3. DTO'ya map edilir
            // var items = _mapper.Map<List<CategoryDto>>(categories);

            // 4. Response oluşturulur
            return new GetAllCategoriesQueryResponse
            {
                Items = new(), // mapped items buraya gelecek
                TotalCount = 0, // totalCount buraya gelecek
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
