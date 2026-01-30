

namespace UsapV2.Client.Services
{
    public class AnonymousIdentityService
    {
        private const string CookieName = "anon_id";
        private readonly IHttpContextAccessor _http;
        private readonly ILogger<AnonymousIdentityService> _logger;
      
        private string? _cachedAnonId; // Cache the ID

        public AnonymousIdentityService(IHttpContextAccessor http, ILogger<AnonymousIdentityService> logger)
        {
            _http = http;
            _logger = logger;
       
        }

        public async Task<string> GetOrCreate(CancellationToken cancellationToken = default)
        {
            // Return cached if available
            if (!string.IsNullOrEmpty(_cachedAnonId))
                return _cachedAnonId;

            var context = _http.HttpContext;
            if (context == null)
                _logger.LogError("HttpContext not available");

            if (context!.Request.Cookies.TryGetValue(CookieName, out var anon_id))
            {
                _cachedAnonId = anon_id;
                Console.WriteLine($"Retrieved existing anon_id from cookie: {anon_id}");
                return anon_id;
            }

            anon_id = Guid.NewGuid().ToString();
    

            context.Response.Cookies.Append(CookieName, anon_id, new CookieOptions
            {
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                HttpOnly = true,
                Secure = true,
                Expires = DateTimeOffset.UtcNow.AddYears(1) // Make it persistent
            });

            _cachedAnonId = anon_id;
            Console.WriteLine($"Created new anon_id and set cookie: {anon_id}");

            return anon_id;
        }

        public string? GetCurrent()
        {
            return _cachedAnonId ?? _http.HttpContext?.Request.Cookies[CookieName];
        }
    }
}
