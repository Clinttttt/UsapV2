using Usap.Contracts.Chats;

namespace Usap.Web.Services;

public interface IUsapApiClient
{
    Task EnsureAnonymousUserAsync(Guid anonymousId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ConversationSummaryResponse>> ListConversationsAsync(
        Guid anonymousId,
        CancellationToken cancellationToken = default);

    Task<ConversationResponse?> GetConversationAsync(
        Guid anonymousId,
        Guid matchId,
        CancellationToken cancellationToken = default);

    Task SendMessageAsync(
        Guid anonymousId,
        SendMessageRequest request,
        CancellationToken cancellationToken = default);
}
