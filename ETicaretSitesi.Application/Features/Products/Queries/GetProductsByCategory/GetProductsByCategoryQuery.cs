using MediatR;
using ETicaretSitesi.Application.Common.Dtos.Products;

namespace ETicaretSitesi.Application.Features.Products.Queries.GetProductsByCategory
{
    public record GetProductsByCategoryQuery(
        Guid CategoryId,
        int PageNumber = 1,
        int PageSize = 10,
        string? SortBy = "Name",
        bool IsDescending = false) : IRequest<GetProductsByCategoryQueryResponse>;

    public class GetProductsByCategoryQueryResponse
    {
        public Guid CategoryId { get; set; }
        public List<ProductDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
