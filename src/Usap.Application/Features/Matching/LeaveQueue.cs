using Usap.Application.Abstractions.Presence;

namespace Usap.Application.Features.Matching;

public static class LeaveQueue
{
    public sealed record Command(string ConnectionId);

    public sealed class Handler(IPresenceTracker presence)
    {
        public void Handle(Command command) => presence.StopSearching(command.ConnectionId);
    }
}
