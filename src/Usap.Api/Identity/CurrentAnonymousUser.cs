using Usap.Application.Abstractions.Identity;

namespace Usap.Api.Identity;

internal sealed class CurrentAnonymousUser(IHttpContextAccessor accessor) : ICurrentAnonymousUser
{
    public Guid? Id =>
        accessor.HttpContext is { } context &&
        Guid.TryParse(context.Request.Headers[AnonymousUserHeader.Name], out var anonymousId)
            ? anonymousId
            : null;
}
