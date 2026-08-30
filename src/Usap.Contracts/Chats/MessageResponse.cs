namespace Usap.Contracts.Chats;

public sealed record MessageResponse(
    Guid SenderId,
    string Content,
    DateTime CreatedAtUtc);
