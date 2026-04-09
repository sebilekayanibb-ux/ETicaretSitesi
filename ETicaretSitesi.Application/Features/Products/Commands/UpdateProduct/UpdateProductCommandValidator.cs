using FluentValidation;

namespace ETicaretSitesi.Application.Features.Products.Commands.UpdateProduct
{
    public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Ürün ID'si boş olamaz.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ürün adı boş olamaz.")
                .MaximumLength(150).WithMessage("Ürün adı maksimum 150 karakter olabilir.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.")
                .PrecisionScale(10, 2, true).WithMessage("Fiyat maksimum 2 ondalık basamağa sahip olabilir.");

            RuleFor(x => x.Stock)
                .GreaterThanOrEqualTo(0).WithMessage("Stok negatif olamaz.");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Kategori seçimi zorunludur.");

            RuleFor(x => x.Color)
                .NotEmpty().WithMessage("Lütfen bir renk seçiniz.")
                .MaximumLength(50).WithMessage("Renk maksimum 50 karakter olabilir.");

            RuleFor(x => x.Size)
                .NotEmpty().WithMessage("Lütfen bir beden seçiniz.")
                .MaximumLength(50).WithMessage("Beden maksimum 50 karakter olabilir.");
        }
    }
}
