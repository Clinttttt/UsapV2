namespace Usap.Api.Endpoints.Identity;

internal static class IdentityModule
{
    public static void MapIdentityEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/anonymous-users").WithTags("AnonymousUsers");

        EnsureAnonymousUserEndpoint.Map(group);
    }
}
