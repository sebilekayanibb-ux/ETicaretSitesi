using MediatR;
using ETicaretSitesi.Application.Common.Dtos.Products;

namespace ETicaretSitesi.Application.Features.Products.Queries.GetAllProducts
{
    public record GetAllProductsQuery(
        int PageNumber = 1,
        int PageSize = 10,
        string? SortBy = "Name", // Name, Price, CreatedDate
        bool IsDescending = false) : IRequest<GetAllProductsQueryResponse>;

    public class GetAllProductsQueryResponse
    {
        public List<ProductDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
