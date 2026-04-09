using AutoMapper;
using ETicaretSitesi.Application.Common.Dtos.Orders;
using ETicaretSitesi.Application.Common.Interfaces;
using MediatR;

namespace ETicaretSitesi.Application.Features.Orders.Queries.GetOrderByNumber
{
    public class GetOrderByNumberHandler : IRequestHandler<GetOrderByNumberQuery, OrderDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetOrderByNumberHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<OrderDto?> Handle(GetOrderByNumberQuery request, CancellationToken cancellationToken)
        {
            var order = await _unitOfWork.OrderRepository.GetByOrderNumberAsync(request.OrderNumber);
            if (order == null)
                return null;

            return _mapper.Map<OrderDto>(order);
        }
    }
}
