using Usap.Contracts.Users;

namespace Usap.Contracts.Chats;

public sealed record ConversationResponse(
    Guid MatchId,
    Guid CounterpartId,
    AvatarResponse Counterpart,
    IReadOnlyList<MessageResponse> Messages);
