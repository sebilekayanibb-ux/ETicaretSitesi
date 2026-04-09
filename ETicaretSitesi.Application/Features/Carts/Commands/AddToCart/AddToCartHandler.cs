using ETicaretSitesi.Application.Common.Interfaces;
using ETicaretSitesi.Domain.Entities.Cart;
using MediatR;

namespace ETicaretSitesi.Application.Features.Carts.Commands.AddToCart
{
    public class AddToCartHandler : IRequestHandler<AddToCartCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddToCartHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(AddToCartCommand request, CancellationToken cancellationToken)
        {
            var cart = await _unitOfWork.CartRepository.GetByOwnerAsync(request.OwnerType, request.OwnerId);

            if (cart == null)
            {
                cart = new Cart(request.OwnerType, request.OwnerId);
                await _unitOfWork.CartRepository.AddAsync(cart);
            }

            var cartItem = new CartItem(cart.Id, request.ProductId, request.Quantity, request.UnitPrice);
            cart.AddItem(cartItem);

            await _unitOfWork.SaveChangesAsync();

            return cart.Id;
        }
    }
}
