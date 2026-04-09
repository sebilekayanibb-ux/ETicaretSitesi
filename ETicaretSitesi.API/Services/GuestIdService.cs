namespace ETicaretSitesi.API.Services
{
    public class GuestIdService : IGuestIdService
    {
        private const string CookieName = "guest_id";
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GuestIdService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid GetOrCreateGuestId()
        {
            var context = _httpContextAccessor.HttpContext!;

            if (context.Request.Cookies.TryGetValue(CookieName, out var raw) && Guid.TryParse(raw, out var existing))
                return existing;

            var newId = Guid.NewGuid();
            context.Response.Cookies.Append(CookieName, newId.ToString(), new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(30)
            });

            return newId;
        }
    }
}
