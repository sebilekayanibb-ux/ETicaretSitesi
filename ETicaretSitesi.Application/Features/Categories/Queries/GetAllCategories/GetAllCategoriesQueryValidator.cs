using FluentValidation;

namespace ETicaretSitesi.Application.Features.Categories.Queries.GetAllCategories
{
    public class GetAllCategoriesQueryValidator : AbstractValidator<GetAllCategoriesQuery>
    {
        public GetAllCategoriesQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1).WithMessage("Sayfa numarası 1'den başlamalıdır.");

            RuleFor(x => x.PageSize)
                .GreaterThan(0).WithMessage("Sayfa boyutu 0'dan büyük olmalıdır.")
                .LessThanOrEqualTo(100).WithMessage("Sayfa boyutu maksimum 100 olabilir.");

            RuleFor(x => x.SortBy)
                .Must(x => x == null || new[] { "Name", "CreatedDate" }.Contains(x))
                .WithMessage("SortBy sadece Name veya CreatedDate olabilir.");
        }
    }
}
