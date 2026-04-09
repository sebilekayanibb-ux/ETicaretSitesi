using FluentValidation;

namespace ETicaretSitesi.Application.Features.Carts.Queries.GetCart
{
    public class GetCartQueryValidator : AbstractValidator<GetCartQuery>
    {
        public GetCartQueryValidator()
        {
            RuleFor(x => x.CartId)
                .NotEqual(Guid.Empty).WithMessage("Sepet kimliği boş olamaz.");
        }
    }
}
