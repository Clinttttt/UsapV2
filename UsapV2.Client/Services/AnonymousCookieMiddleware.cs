namespace UsapV2.Client.Services
{
    public class AnonymousCookieMiddleware
    {

        private const string CookieName = "anon_id";
        private readonly RequestDelegate _next;
        public AnonymousCookieMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            if (!context.Request.Cookies.TryGetValue(CookieName, out var anony_id))
            {
                anony_id = Guid.NewGuid().ToString();

                context.Response.Cookies.Append(CookieName, anony_id, new CookieOptions
                {
                    IsEssential = true,
                    SameSite = SameSiteMode.None,
                    HttpOnly = true,
                    Secure = true,
                    Expires = DateTimeOffset.UtcNow.AddYears(1)
                });
                context.Items["anon_id"] = anony_id;
            }
            await _next(context);
        }
    }
}

