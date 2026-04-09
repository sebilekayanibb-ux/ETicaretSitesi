using AutoMapper;
using ETicaretSitesi.Application.Common.Dtos.Carts;
using ETicaretSitesi.Application.Common.Dtos.Orders;
using ETicaretSitesi.Domain.Entities.Cart;
using ETicaretSitesi.Domain.Entities.Order;

namespace ETicaretSitesi.Application.Common.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Order Mappings
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => GetOrderStatusDisplay(src.Status)))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));

            CreateMap<OrderItem, OrderItemDto>();
            CreateMap<CreateOrderDto, Order>().ReverseMap();
            CreateMap<CreateOrderItemDto, OrderItem>().ReverseMap();

            // Cart Mappings
            CreateMap<Cart, CartDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.CartItems))
                .ForMember(dest => dest.OwnerType, opt => opt.MapFrom(src => src.OwnerType))
                .ForMember(dest => dest.OwnerId, opt => opt.MapFrom(src => src.OwnerId));

            CreateMap<CartItem, CartItemDto>();
            CreateMap<AddToCartDto, CartItem>();
        }

        private static string GetOrderStatusDisplay(OrderStatus status) => status switch
        {
            OrderStatus.OrderReceived => "Siparişiniz Alındı",
            OrderStatus.BeingPrepared => "Hazırlanıyor",
            OrderStatus.Packaged => "Paketlendi",
            OrderStatus.InShipment => "Kargoda",
            OrderStatus.Delivered => "Teslim Edildi",
            OrderStatus.Cancelled => "İptal Edildi",
            _ => "Bilinmeyen Durum"
        };
    }
}
