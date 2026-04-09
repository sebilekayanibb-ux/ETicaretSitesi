using MediatR;
using ETicaretSitesi.Application.Common.Dtos.Categories;

namespace ETicaretSitesi.Application.Features.Categories.Queries.GetCategoryById
{
    public record GetCategoryByIdQuery(Guid Id) : IRequest<CategoryDto>;
}
