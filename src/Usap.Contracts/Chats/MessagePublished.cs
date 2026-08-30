namespace Usap.Contracts.Chats;

public sealed record MessagePublished(
    Guid MatchId,
    Guid SenderId,
    string Content,
    DateTime CreatedAtUtc);
