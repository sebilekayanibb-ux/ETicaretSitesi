using ETicaretSitesi.API.Controllers.Base;
using ETicaretSitesi.API.Services;
using ETicaretSitesi.Application.Common.Dtos.Carts;
using ETicaretSitesi.Application.Features.Carts.Commands.AddToCart;
using ETicaretSitesi.Application.Features.Carts.Commands.ClearCart;
using ETicaretSitesi.Application.Features.Carts.Commands.RemoveFromCart;
using ETicaretSitesi.Application.Features.Carts.Commands.UpdateCartItem;
using ETicaretSitesi.Application.Features.Carts.Queries.GetUserCart;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ETicaretSitesi.API.Controllers
{
    [Route("api/[controller]")]
    public class CartController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public CartController(IMediator mediator, IGuestIdService guestIdService)
            : base(guestIdService)
        {
            _mediator = mediator;
        }

        // GET /api/cart
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var (ownerType, ownerId) = ResolveOwner();
            var result = await _mediator.Send(new GetUserCartQuery(ownerType, ownerId));
            return Ok(result);
        }

        // POST /api/cart/items
        [HttpPost("items")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            var (ownerType, ownerId) = ResolveOwner();
            var cartId = await _mediator.Send(
                new AddToCartCommand(ownerType, ownerId, dto.ProductId, dto.Quantity, dto.UnitPrice));
            return Ok(new { cartId });
        }

        // PUT /api/cart/items/{itemId}
        [HttpPut("items/{itemId:guid}")]
        public async Task<IActionResult> UpdateCartItem(Guid itemId, [FromBody] UpdateCartItemDto dto)
        {
            var cart = await ResolveCartAsync();
            if (cart == null) return NotFound("Sepet bulunamadı.");

            var result = await _mediator.Send(new UpdateCartItemCommand(cart.Id, itemId, dto.NewQuantity));
            return result ? NoContent() : NotFound();
        }

        // DELETE /api/cart/items/{itemId}
        [HttpDelete("items/{itemId:guid}")]
        public async Task<IActionResult> RemoveFromCart(Guid itemId)
        {
            var cart = await ResolveCartAsync();
            if (cart == null) return NotFound("Sepet bulunamadı.");

            var result = await _mediator.Send(new RemoveFromCartCommand(cart.Id, itemId));
            return result ? NoContent() : NotFound();
        }

        // DELETE /api/cart
        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            var cart = await ResolveCartAsync();
            if (cart == null) return NotFound("Sepet bulunamadı.");

            var result = await _mediator.Send(new ClearCartCommand(cart.Id));
            return result ? NoContent() : NotFound();
        }

        // ─────────────── cart-specific helper ───────────────

        private async Task<CartDto?> ResolveCartAsync()
        {
            var (ownerType, ownerId) = ResolveOwner();
            return await _mediator.Send(new GetUserCartQuery(ownerType, ownerId));
        }
    }
}

