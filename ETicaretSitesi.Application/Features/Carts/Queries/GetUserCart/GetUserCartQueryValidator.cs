using FluentValidation;

namespace ETicaretSitesi.Application.Features.Carts.Queries.GetUserCart
{
    public class GetUserCartQueryValidator : AbstractValidator<GetUserCartQuery>
    {
        public GetUserCartQueryValidator()
        {
            RuleFor(x => x.OwnerId)
                .NotEqual(Guid.Empty).WithMessage("Sahip kimliği boş olamaz.");
        }
    }
}
