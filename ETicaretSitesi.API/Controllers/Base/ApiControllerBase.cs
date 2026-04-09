using ETicaretSitesi.API.Services;
using ETicaretSitesi.Domain.Entities.Cart;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ETicaretSitesi.API.Controllers.Base
{
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected readonly IGuestIdService GuestIdService;

        protected ApiControllerBase(IGuestIdService guestIdService)
        {
            GuestIdService = guestIdService;
        }

        protected (CartOwnerType OwnerType, Guid OwnerId) ResolveOwner()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (claim != null && Guid.TryParse(claim, out var userId))
                    return (CartOwnerType.User, userId);
            }

            return (CartOwnerType.Guest, GuestIdService.GetOrCreateGuestId());
        }
    }
}
