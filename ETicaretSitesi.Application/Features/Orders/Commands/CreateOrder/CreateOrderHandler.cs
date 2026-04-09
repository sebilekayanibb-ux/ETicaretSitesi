using AutoMapper;
using ETicaretSitesi.Application.Common.Interfaces;
using ETicaretSitesi.Domain.Entities.Order;
using MediatR;

namespace ETicaretSitesi.Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateOrderHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var order = new Order(
                request.UserId,
                request.ShippingAddress,
                request.BillingAddress,
                request.PaymentMethod,
                request.Notes);

            foreach (var itemDto in request.Items)
            {
                var orderItem = new OrderItem(
                    order.Id,
                    itemDto.ProductId,
                    itemDto.ProductName,
                    itemDto.ProductColor,
                    itemDto.ProductSize,
                    itemDto.UnitPrice,
                    itemDto.Quantity);

                order.AddItem(orderItem);
            }

            order.SetPricingInfo(request.ShippingCost, request.DiscountAmount, request.CODServiceFee);

            await _unitOfWork.OrderRepository.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return order.Id;
        }
    }
}
