using ETicaretSitesi.Application.Common.Dtos.Orders;
using MediatR;

namespace ETicaretSitesi.Application.Features.Orders.Commands.CreateOrder
{
    public record CreateOrderCommand(
        Guid UserId,
        string ShippingAddress,
        string? BillingAddress,
        string? PaymentMethod,
        List<CreateOrderItemDto> Items,
        decimal ShippingCost = 0,
        decimal DiscountAmount = 0,
        decimal CODServiceFee = 0,
        string? Notes = null) : IRequest<Guid>;
}
