using Usap.Api.Extensions;
using Usap.Application.Features.Chats;

namespace Usap.Api.Endpoints.Chats;

internal static class GetConversationEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/{matchId:guid}", async (
                Guid matchId,
                GetConversation.Handler handler,
                CancellationToken cancellationToken) =>
            {
                var result = await handler.Handle(
                    new GetConversation.Query(matchId),
                    cancellationToken);

                return result.ToHttpResult();
            })
            .WithName("GetConversation");
}
