using ETicaretSitesi.Application.Common.Interfaces;
using MediatR;

namespace ETicaretSitesi.Application.Features.Carts.Commands.ClearCart
{
    public class ClearCartHandler : IRequestHandler<ClearCartCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClearCartHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(ClearCartCommand request, CancellationToken cancellationToken)
        {
            var cart = await _unitOfWork.CartRepository.GetWithItemsAsync(request.CartId);
            if (cart == null)
                throw new InvalidOperationException($"Sepet bulunamadı: {request.CartId}");

            cart.Clear();

            await _unitOfWork.CartRepository.UpdateAsync(cart);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
