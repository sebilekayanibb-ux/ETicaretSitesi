using ETicaretSitesi.Application.Common.Interfaces;
using MediatR;

namespace ETicaretSitesi.Application.Features.Carts.Commands.RemoveFromCart
{
    public class RemoveFromCartHandler : IRequestHandler<RemoveFromCartCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RemoveFromCartHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
        {
            var cart = await _unitOfWork.CartRepository.GetWithItemsAsync(request.CartId);
            if (cart == null)
                throw new InvalidOperationException($"Sepet bulunamadı: {request.CartId}");

            cart.RemoveItem(request.CartItemId);

            await _unitOfWork.CartRepository.UpdateAsync(cart);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
