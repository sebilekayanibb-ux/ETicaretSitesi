using AutoMapper;
using ETicaretSitesi.Application.Common.Dtos.Carts;
using ETicaretSitesi.Application.Common.Interfaces;
using MediatR;

namespace ETicaretSitesi.Application.Features.Carts.Queries.GetUserCart
{
    public class GetUserCartHandler : IRequestHandler<GetUserCartQuery, CartDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetUserCartHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CartDto> Handle(GetUserCartQuery request, CancellationToken cancellationToken)
        {
            var cart = await _unitOfWork.CartRepository.GetByOwnerAsync(request.OwnerType, request.OwnerId);
            if (cart == null)
                return new CartDto { OwnerType = request.OwnerType, OwnerId = request.OwnerId };

            return _mapper.Map<CartDto>(cart);
        }
    }
}
