using FluentValidation;

namespace ETicaretSitesi.Application.Features.Orders.Commands.SetShippingInfo
{
    public class SetShippingInfoCommandValidator : AbstractValidator<SetShippingInfoCommand>
    {
        public SetShippingInfoCommandValidator()
        {
            RuleFor(x => x.OrderId)
                .NotEqual(Guid.Empty).WithMessage("Sipariş kimliği boş olamaz.");

            RuleFor(x => x.TrackingNumber)
                .NotEmpty().WithMessage("Takip numarası boş olamaz.")
                .MaximumLength(100).WithMessage("Takip numarası maksimum 100 karakter olabilir.");

            RuleFor(x => x.ShippingCarrier)
                .NotEmpty().WithMessage("Kargo şirketi boş olamaz.")
                .MaximumLength(100).WithMessage("Kargo şirketi maksimum 100 karakter olabilir.");

            RuleFor(x => x.EstimatedDeliveryDate)
                .GreaterThan(DateTime.Now).WithMessage("Tahmini teslimat tarihi gelecekteki bir tarih olmalıdır.");
        }
    }
}
