using Microsoft.AspNetCore.SignalR;
using Usap.Api.Hubs;
using Usap.Application.Abstractions.Realtime;
using Usap.Contracts.Chats;

namespace Usap.Api.Realtime;

internal sealed class SignalRChatNotifier(IHubContext<UserHub, IUserHubClient> hubContext) : IChatNotifier
{
    public Task MessagePublishedAsync(MessagePublished message, CancellationToken cancellationToken) =>
        hubContext.Clients
            .Group(ConversationGroup.For(message.MatchId))
            .ReceiveMessage(message);
}
