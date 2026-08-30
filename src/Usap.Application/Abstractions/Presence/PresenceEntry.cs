namespace Usap.Application.Abstractions.Presence;

public sealed record PresenceEntry(
    Guid AnonymousId,
    string ConnectionId,
    bool IsSearching,
    Guid? MatchId);
