using ETicaretSitesi.Application.Common.Interfaces;
using ETicaretSitesi.Domain.Entities.Order;
using MediatR;

namespace ETicaretSitesi.Application.Features.Orders.Commands.UpdateOrderStatus
{
    public class UpdateOrderStatusHandler : IRequestHandler<UpdateOrderStatusCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateOrderStatusHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
        {
            var order = await _unitOfWork.OrderRepository.GetByIdAsync(request.OrderId);
            if (order == null)
                throw new InvalidOperationException($"Sipariş bulunamadı: {request.OrderId}");

            var newStatus = (OrderStatus)request.NewStatusValue;

            switch (newStatus)
            {
                case OrderStatus.BeingPrepared:
                    order.MarkAsPreparing();
                    break;
                case OrderStatus.Packaged:
                    order.MarkAsPackaged();
                    break;
                case OrderStatus.InShipment:
                    order.MarkAsInShipment();
                    break;
                case OrderStatus.Delivered:
                    order.MarkAsDelivered();
                    break;
                case OrderStatus.Cancelled:
                    order.Cancel();
                    break;
                default:
                    throw new InvalidOperationException($"Geçersiz sipariş durumu: {newStatus}");
            }

            await _unitOfWork.OrderRepository.UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
