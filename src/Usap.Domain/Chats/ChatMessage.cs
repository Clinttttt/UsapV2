using Usap.Domain.Abstractions;

namespace Usap.Domain.Chats;

public sealed class ChatMessage
{
    public const int MaxContentLength = 2_000;

    private ChatMessage()
    {
    }

    public Guid Id { get; private set; }

    public Guid MatchSessionId { get; private set; }

    public Guid SenderId { get; private set; }

    public string Content { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; }

    public static Result<ChatMessage> Create(
        Guid matchSessionId,
        Guid senderId,
        string content,
        DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return Result<ChatMessage>.Failure(ChatErrors.EmptyContent);
        }

        var trimmed = content.Trim();

        if (trimmed.Length > MaxContentLength)
        {
            return Result<ChatMessage>.Failure(ChatErrors.ContentTooLong);
        }

        return Result<ChatMessage>.Success(new ChatMessage
        {
            Id = Guid.NewGuid(),
            MatchSessionId = matchSessionId,
            SenderId = senderId,
            Content = trimmed,
            CreatedAt = createdAt
        });
    }
}
