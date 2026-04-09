using FluentValidation;

namespace ETicaretSitesi.Application.Features.Orders.Commands.CancelOrder
{
    public class CancelOrderCommandValidator : AbstractValidator<CancelOrderCommand>
    {
        public CancelOrderCommandValidator()
        {
            RuleFor(x => x.OrderId)
                .NotEqual(Guid.Empty).WithMessage("Sipariş kimliği boş olamaz.");
        }
    }
}
