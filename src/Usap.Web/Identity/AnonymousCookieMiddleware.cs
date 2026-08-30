using Usap.Web.Services;

namespace Usap.Web.Identity;

public sealed class AnonymousCookieMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context, IUsapApiClient apiClient)
    {
        if (context.Request.Cookies.TryGetValue(AnonymousUserCookie.Name, out var existing) &&
            Guid.TryParse(existing, out var existingId))
        {
            context.Items[AnonymousUserCookie.Name] = existingId;
            await next(context);
            return;
        }

        var anonymousId = Guid.NewGuid();

        context.Response.Cookies.Append(
            AnonymousUserCookie.Name,
            anonymousId.ToString(),
            AnonymousUserCookie.Options());

        context.Items[AnonymousUserCookie.Name] = anonymousId;

        await apiClient.EnsureAnonymousUserAsync(anonymousId, context.RequestAborted);

        await next(context);
    }
}
