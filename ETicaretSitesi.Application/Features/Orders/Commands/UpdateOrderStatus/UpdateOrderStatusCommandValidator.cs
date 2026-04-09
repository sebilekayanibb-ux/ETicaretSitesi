using FluentValidation;

namespace ETicaretSitesi.Application.Features.Orders.Commands.UpdateOrderStatus
{
    public class UpdateOrderStatusCommandValidator : AbstractValidator<UpdateOrderStatusCommand>
    {
        public UpdateOrderStatusCommandValidator()
        {
            RuleFor(x => x.OrderId)
                .NotEqual(Guid.Empty).WithMessage("Sipariş kimliği boş olamaz.");

            RuleFor(x => x.NewStatusValue)
                .InclusiveBetween(0, 4).WithMessage("Geçersiz sipariş durumu.");
        }
    }
}
