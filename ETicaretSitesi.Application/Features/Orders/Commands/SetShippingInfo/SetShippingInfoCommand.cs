using MediatR;

namespace ETicaretSitesi.Application.Features.Orders.Commands.SetShippingInfo
{
    public record SetShippingInfoCommand(
        Guid OrderId,
        string TrackingNumber,
        string ShippingCarrier,
        DateTime? EstimatedDeliveryDate = null) : IRequest<bool>;
}
