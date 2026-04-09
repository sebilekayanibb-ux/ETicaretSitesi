using FluentValidation;

namespace ETicaretSitesi.Application.Features.Carts.Commands.UpdateCartItem
{
    public class UpdateCartItemCommandValidator : AbstractValidator<UpdateCartItemCommand>
    {
        public UpdateCartItemCommandValidator()
        {
            RuleFor(x => x.CartId)
                .NotEqual(Guid.Empty).WithMessage("Sepet kimliği boş olamaz.");

            RuleFor(x => x.CartItemId)
                .NotEqual(Guid.Empty).WithMessage("Sepet öğesi kimliği boş olamaz.");

            RuleFor(x => x.NewQuantity)
                .GreaterThan(0).WithMessage("Yeni miktar 0'dan büyük olmalıdır.")
                .LessThanOrEqualTo(1000).WithMessage("Miktar maksimum 1000 olabilir.");
        }
    }
}
