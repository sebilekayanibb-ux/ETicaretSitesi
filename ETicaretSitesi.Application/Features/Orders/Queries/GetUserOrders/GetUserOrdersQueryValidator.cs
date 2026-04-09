using FluentValidation;

namespace ETicaretSitesi.Application.Features.Orders.Queries.GetUserOrders
{
    public class GetUserOrdersQueryValidator : AbstractValidator<GetUserOrdersQuery>
    {
        public GetUserOrdersQueryValidator()
        {
            RuleFor(x => x.UserId)
                .NotEqual(Guid.Empty).WithMessage("Kullanıcı kimliği boş olamaz.");

            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1).WithMessage("Sayfa numarası 1'den başlamalıdır.");

            RuleFor(x => x.PageSize)
                .GreaterThan(0).WithMessage("Sayfa boyutu 0'dan büyük olmalıdır.")
                .LessThanOrEqualTo(100).WithMessage("Sayfa boyutu maksimum 100 olabilir.");
        }
    }
}
