using Usap.Application.Abstractions.Presence;

namespace Usap.Application.Features.Matching;

public static class JoinQueue
{
    public sealed record Command(Guid AnonymousId, string ConnectionId);

    public sealed class Handler(IPresenceTracker presence)
    {
        public void Handle(Command command) =>
            presence.StartSearching(command.ConnectionId, command.AnonymousId);
    }
}
