using FluentValidation;

namespace ETicaretSitesi.Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEqual(Guid.Empty).WithMessage("Kullanıcı kimliği boş olamaz.");

            RuleFor(x => x.ShippingAddress)
                .NotEmpty().WithMessage("Teslimat adresi boş olamaz.")
                .MaximumLength(500).WithMessage("Teslimat adresi maksimum 500 karakter olabilir.");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("Siparişte en az bir ürün olmalıdır.")
                .Must(x => x.Count > 0).WithMessage("Siparişte en az bir ürün olmalıdır.");

            RuleForEach(x => x.Items)
                .ChildRules(item =>
                {
                    item.RuleFor(i => i.ProductId)
                        .NotEqual(Guid.Empty).WithMessage("Ürün kimliği boş olamaz.");

                    item.RuleFor(i => i.Quantity)
                        .GreaterThan(0).WithMessage("Miktar 0'dan büyük olmalıdır.")
                        .LessThanOrEqualTo(1000).WithMessage("Miktar maksimum 1000 olabilir.");

                    item.RuleFor(i => i.UnitPrice)
                        .GreaterThan(0).WithMessage("Birim fiyatı 0'dan büyük olmalıdır.");
                });

            RuleFor(x => x.ShippingCost)
                .GreaterThanOrEqualTo(0).WithMessage("Kargo ücreti negatif olamaz.");

            RuleFor(x => x.DiscountAmount)
                .GreaterThanOrEqualTo(0).WithMessage("İndirim tutarı negatif olamaz.");

            RuleFor(x => x.CODServiceFee)
                .GreaterThanOrEqualTo(0).WithMessage("Kapıda ödeme ücreti negatif olamaz.");
        }
    }
}
