using Usap.Domain.Abstractions;

namespace Usap.Domain.Chats;

public static class ChatErrors
{
    public static readonly Error EmptyContent = Error.Validation(
        "chat.empty_content",
        "A message cannot be empty.");

    public static readonly Error ContentTooLong = Error.Validation(
        "chat.content_too_long",
        $"A message cannot exceed {ChatMessage.MaxContentLength} characters.");
}
