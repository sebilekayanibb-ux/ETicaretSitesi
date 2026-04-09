using FluentValidation;

namespace ETicaretSitesi.Application.Features.Carts.Commands.RemoveFromCart
{
    public class RemoveFromCartCommandValidator : AbstractValidator<RemoveFromCartCommand>
    {
        public RemoveFromCartCommandValidator()
        {
            RuleFor(x => x.CartId)
                .NotEqual(Guid.Empty).WithMessage("Sepet kimliği boş olamaz.");

            RuleFor(x => x.CartItemId)
                .NotEqual(Guid.Empty).WithMessage("Sepet öğesi kimliği boş olamaz.");
        }
    }
}
