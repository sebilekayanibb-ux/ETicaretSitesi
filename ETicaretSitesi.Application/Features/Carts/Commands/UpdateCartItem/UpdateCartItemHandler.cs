using ETicaretSitesi.Application.Common.Interfaces;
using MediatR;

namespace ETicaretSitesi.Application.Features.Carts.Commands.UpdateCartItem
{
    public class UpdateCartItemHandler : IRequestHandler<UpdateCartItemCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCartItemHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
        {
            var cart = await _unitOfWork.CartRepository.GetWithItemsAsync(request.CartId);
            if (cart == null)
                throw new InvalidOperationException($"Sepet bulunamadı: {request.CartId}");

            cart.UpdateItemQuantity(request.CartItemId, request.NewQuantity);

            await _unitOfWork.CartRepository.UpdateAsync(cart);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
