using AutoMapper;
using ETicaretSitesi.Application.Common.Dtos.Carts;
using ETicaretSitesi.Application.Common.Interfaces;
using MediatR;

namespace ETicaretSitesi.Application.Features.Carts.Queries.GetCart
{
    public class GetCartHandler : IRequestHandler<GetCartQuery, CartDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetCartHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CartDto?> Handle(GetCartQuery request, CancellationToken cancellationToken)
        {
            var cart = await _unitOfWork.CartRepository.GetWithItemsAsync(request.CartId);
            if (cart == null)
                return null;

            return _mapper.Map<CartDto>(cart);
        }
    }
}
