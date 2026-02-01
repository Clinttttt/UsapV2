
namespace UsapV2.Client.Services
{
    public class CookieHandler : DelegatingHandler
    {
        private IHttpContextAccessor _contextAccessor;
        public CookieHandler(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var _http = _contextAccessor.HttpContext;
            if (_http != null)
            {
                var anon_id = _http.Request.Cookies["anon_id"];
                if (anon_id != null)
                {
                    request.Headers.Add("Cookie", $"anon_id={anon_id}");
                }

            }
            return await base.SendAsync(request, cancellationToken);

        }

    }
}
