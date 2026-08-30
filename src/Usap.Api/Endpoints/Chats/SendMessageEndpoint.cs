using Usap.Api.Extensions;
using Usap.Application.Features.Chats;
using Usap.Contracts.Chats;

namespace Usap.Api.Endpoints.Chats;

internal static class SendMessageEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/", async (
                SendMessageRequest request,
                SendMessage.Handler handler,
                CancellationToken cancellationToken) =>
            {
                var result = await handler.Handle(
                    new SendMessage.Command(request.MatchId, request.Content),
                    cancellationToken);

                return result.ToHttpResult();
            })
            .WithName("SendMessage");
}
