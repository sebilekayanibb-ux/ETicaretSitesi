using ETicaretSitesi.Application.Common.Interfaces;
using MediatR;

namespace ETicaretSitesi.Application.Features.Orders.Commands.SetShippingInfo
{
    public class SetShippingInfoHandler : IRequestHandler<SetShippingInfoCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SetShippingInfoHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(SetShippingInfoCommand request, CancellationToken cancellationToken)
        {
            var order = await _unitOfWork.OrderRepository.GetByIdAsync(request.OrderId);
            if (order == null)
                throw new InvalidOperationException($"Sipariş bulunamadı: {request.OrderId}");

            order.SetShippingInfo(request.TrackingNumber, request.ShippingCarrier, request.EstimatedDeliveryDate);

            await _unitOfWork.OrderRepository.UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
