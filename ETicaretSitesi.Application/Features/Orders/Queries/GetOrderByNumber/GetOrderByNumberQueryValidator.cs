using FluentValidation;

namespace ETicaretSitesi.Application.Features.Orders.Queries.GetOrderByNumber
{
    public class GetOrderByNumberQueryValidator : AbstractValidator<GetOrderByNumberQuery>
    {
        public GetOrderByNumberQueryValidator()
        {
            RuleFor(x => x.OrderNumber)
                .NotEmpty().WithMessage("Sipariş numarası boş olamaz.")
                .MaximumLength(50).WithMessage("Sipariş numarası maksimum 50 karakter olabilir.");
        }
    }
}
