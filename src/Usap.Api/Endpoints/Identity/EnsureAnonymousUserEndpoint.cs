using Usap.Api.Extensions;
using Usap.Application.Features.Identity;

namespace Usap.Api.Endpoints.Identity;

internal static class EnsureAnonymousUserEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/me", async (
                EnsureAnonymousUser.Handler handler,
                CancellationToken cancellationToken) =>
            {
                var result = await handler.Handle(cancellationToken);

                return result.ToHttpResult();
            })
            .WithName("EnsureAnonymousUser");
}
