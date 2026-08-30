using System.Collections.Concurrent;
using Usap.Application.Abstractions.Presence;

namespace Usap.Infrastructure.Presence;

internal sealed class InMemoryPresenceTracker : IPresenceTracker
{
    private readonly ConcurrentDictionary<string, PresenceEntry> _connections = new();

    public int ConnectionCount => _connections.Count;

    public void Connect(string connectionId, Guid anonymousId)
    {
        DropOtherConnections(connectionId, anonymousId);

        _connections[connectionId] = new PresenceEntry(anonymousId, connectionId, false, null);
    }

    public void Disconnect(string connectionId) => _connections.TryRemove(connectionId, out _);

    public void StartSearching(string connectionId, Guid anonymousId)
    {
        DropOtherConnections(connectionId, anonymousId);

        _connections[connectionId] = new PresenceEntry(anonymousId, connectionId, true, null);
    }

    public void StopSearching(string connectionId)
    {
        if (_connections.TryGetValue(connectionId, out var entry))
        {
            _connections[connectionId] = entry with { IsSearching = false };
        }
    }

    public void Pair(string firstConnectionId, string secondConnectionId, Guid matchId)
    {
        MarkMatched(firstConnectionId, matchId);
        MarkMatched(secondConnectionId, matchId);
    }

    public PresenceEntry? Find(string connectionId) =>
        _connections.TryGetValue(connectionId, out var entry) ? entry : null;

    public PresenceEntry? FindWaiting(Guid anonymousId) =>
        _connections.Values.FirstOrDefault(entry =>
            entry.AnonymousId == anonymousId && entry.IsSearching && entry.MatchId is null);

    public IReadOnlyList<PresenceEntry> Waiting() =>
        _connections.Values
            .Where(entry => entry.IsSearching && entry.MatchId is null)
            .ToList();

    private void MarkMatched(string connectionId, Guid matchId)
    {
        if (_connections.TryGetValue(connectionId, out var entry))
        {
            _connections[connectionId] = entry with { IsSearching = false, MatchId = matchId };
        }
    }

    private void DropOtherConnections(string connectionId, Guid anonymousId)
    {
        var stale = _connections
            .Where(pair => pair.Value.AnonymousId == anonymousId && pair.Key != connectionId)
            .Select(pair => pair.Key)
            .ToList();

        foreach (var key in stale)
        {
            _connections.TryRemove(key, out _);
        }
    }
}
