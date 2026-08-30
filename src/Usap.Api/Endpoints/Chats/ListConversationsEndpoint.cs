using Usap.Api.Extensions;
using Usap.Application.Features.Chats;

namespace Usap.Api.Endpoints.Chats;

internal static class ListConversationsEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", async (
                ListConversations.Handler handler,
                CancellationToken cancellationToken) =>
            {
                var result = await handler.Handle(cancellationToken);

                return result.ToHttpResult();
            })
            .WithName("ListConversations");
}
