using FluentValidation;

namespace ETicaretSitesi.Application.Features.Products.Queries.GetProductsByCategory
{
    public class GetProductsByCategoryQueryValidator : AbstractValidator<GetProductsByCategoryQuery>
    {
        public GetProductsByCategoryQueryValidator()
        {
            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Kategori ID'si boş olamaz.");

            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1).WithMessage("Sayfa numarası 1'den başlamalıdır.");

            RuleFor(x => x.PageSize)
                .GreaterThan(0).WithMessage("Sayfa boyutu 0'dan büyük olmalıdır.")
                .LessThanOrEqualTo(100).WithMessage("Sayfa boyutu maksimum 100 olabilir.");

            RuleFor(x => x.SortBy)
                .Must(x => x == null || new[] { "Name", "Price", "CreatedDate", "Stock" }.Contains(x))
                .WithMessage("SortBy sadece Name, Price, CreatedDate veya Stock olabilir.");
        }
    }
}
