namespace Usap.Application.Abstractions.Presence;

public interface IPresenceTracker
{
    int ConnectionCount { get; }

    void Connect(string connectionId, Guid anonymousId);

    void Disconnect(string connectionId);

    void StartSearching(string connectionId, Guid anonymousId);

    void StopSearching(string connectionId);

    void Pair(string firstConnectionId, string secondConnectionId, Guid matchId);

    PresenceEntry? Find(string connectionId);

    PresenceEntry? FindWaiting(Guid anonymousId);

    IReadOnlyList<PresenceEntry> Waiting();
}
