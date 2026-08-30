using Usap.Domain.Abstractions;
using Usap.Domain.Chats;

namespace Usap.Domain.Matching;

public sealed class MatchSession
{
    private readonly List<ChatMessage> _messages = [];

    private MatchSession()
    {
    }

    public Guid Id { get; private set; }

    public Guid InitiatorId { get; private set; }

    public Guid ParticipantId { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime StartedAt { get; private set; }

    public IReadOnlyCollection<ChatMessage> Messages => _messages;

    public static Result<MatchSession> Start(Guid initiatorId, Guid participantId, DateTime startedAt)
    {
        if (initiatorId == participantId)
        {
            return Result<MatchSession>.Failure(MatchErrors.SelfMatch);
        }

        return Result<MatchSession>.Success(new MatchSession
        {
            Id = Guid.NewGuid(),
            InitiatorId = initiatorId,
            ParticipantId = participantId,
            IsActive = true,
            StartedAt = startedAt
        });
    }

    public bool Includes(Guid anonymousUserId) =>
        InitiatorId == anonymousUserId || ParticipantId == anonymousUserId;

    public Guid CounterpartOf(Guid anonymousUserId) =>
        InitiatorId == anonymousUserId ? ParticipantId : InitiatorId;

    public void End() => IsActive = false;
}
