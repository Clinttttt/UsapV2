using Usap.Contracts.Users;

namespace Usap.Contracts.Chats;

public sealed record ConversationSummaryResponse(
    Guid MatchId,
    AvatarResponse Counterpart,
    string? LastMessage,
    DateTime? LastMessageAtUtc);
