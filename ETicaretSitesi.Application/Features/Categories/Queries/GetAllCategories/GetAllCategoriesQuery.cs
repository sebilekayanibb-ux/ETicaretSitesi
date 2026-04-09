using MediatR;
using ETicaretSitesi.Application.Common.Dtos.Categories;

namespace ETicaretSitesi.Application.Features.Categories.Queries.GetAllCategories
{
    public record GetAllCategoriesQuery(
        int PageNumber = 1,
        int PageSize = 10,
        bool OnlyActive = true,
        string? SortBy = "Name",
        bool IsDescending = false) : IRequest<GetAllCategoriesQueryResponse>;

    public class GetAllCategoriesQueryResponse
    {
        public List<CategoryDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
