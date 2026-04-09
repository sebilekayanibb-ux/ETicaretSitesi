using MediatR;
using ETicaretSitesi.Application.Common.Dtos.Categories;

namespace ETicaretSitesi.Application.Features.Categories.Queries.GetCategoryById
{
    public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, CategoryDto>
    {
        // Repository enjekte edilecek
        // private readonly ICategoryRepository _repository;
        // private readonly IMapper _mapper;

        public async Task<CategoryDto> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            // 1. Repository'den kategori getirilir
            // var category = await _repository.GetByIdAsync(request.Id);
            // if (category == null)
            //     throw new Exception("Kategori bulunamadı.");

            // 2. DTO'ya map edilir
            // return _mapper.Map<CategoryDto>(category);

            return null;
        }
    }
}
