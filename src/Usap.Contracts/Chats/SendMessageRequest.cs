namespace Usap.Contracts.Chats;

public sealed record SendMessageRequest(Guid MatchId, string Content);
