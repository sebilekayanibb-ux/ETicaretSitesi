using FluentValidation;

namespace ETicaretSitesi.Application.Features.Carts.Commands.ClearCart
{
    public class ClearCartCommandValidator : AbstractValidator<ClearCartCommand>
    {
        public ClearCartCommandValidator()
        {
            RuleFor(x => x.CartId)
                .NotEqual(Guid.Empty).WithMessage("Sepet kimliği boş olamaz.");
        }
    }
}
