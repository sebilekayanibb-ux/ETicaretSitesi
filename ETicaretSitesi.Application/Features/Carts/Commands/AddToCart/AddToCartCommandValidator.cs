using FluentValidation;

namespace ETicaretSitesi.Application.Features.Carts.Commands.AddToCart
{
    public class AddToCartCommandValidator : AbstractValidator<AddToCartCommand>
    {
        public AddToCartCommandValidator()
        {
            RuleFor(x => x.OwnerId)
                .NotEqual(Guid.Empty).WithMessage("Sahip kimliği boş olamaz.");

            RuleFor(x => x.ProductId)
                .NotEqual(Guid.Empty).WithMessage("Ürün kimliği boş olamaz.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Miktar 0'dan büyük olmalıdır.")
                .LessThanOrEqualTo(1000).WithMessage("Miktar maksimum 1000 olabilir.");

            RuleFor(x => x.UnitPrice)
                .GreaterThan(0).WithMessage("Birim fiyatı 0'dan büyük olmalıdır.");
        }
    }
}
