using System.Net;
using System.Net.Http.Json;
using Usap.Contracts.Chats;

namespace Usap.Web.Services;

internal sealed class UsapApiClient(HttpClient httpClient) : IUsapApiClient
{
    private const string AnonymousIdHeader = "X-Anonymous-Id";

    public async Task EnsureAnonymousUserAsync(
        Guid anonymousId,
        CancellationToken cancellationToken = default)
    {
        using var request = Build(HttpMethod.Post, "api/anonymous-users/me", anonymousId);

        using var response = await httpClient.SendAsync(request, cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task<IReadOnlyList<ConversationSummaryResponse>> ListConversationsAsync(
        Guid anonymousId,
        CancellationToken cancellationToken = default)
    {
        using var request = Build(HttpMethod.Get, "api/conversations", anonymousId);

        using var response = await httpClient.SendAsync(request, cancellationToken);

        response.EnsureSuccessStatusCode();

        var conversations = await response.Content
            .ReadFromJsonAsync<List<ConversationSummaryResponse>>(cancellationToken);

        return conversations ?? [];
    }

    public async Task<ConversationResponse?> GetConversationAsync(
        Guid anonymousId,
        Guid matchId,
        CancellationToken cancellationToken = default)
    {
        using var request = Build(HttpMethod.Get, $"api/conversations/{matchId}", anonymousId);

        using var response = await httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ConversationResponse>(cancellationToken);
    }

    public async Task SendMessageAsync(
        Guid anonymousId,
        SendMessageRequest payload,
        CancellationToken cancellationToken = default)
    {
        using var request = Build(HttpMethod.Post, "api/messages", anonymousId);
        request.Content = JsonContent.Create(payload);

        using var response = await httpClient.SendAsync(request, cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    private static HttpRequestMessage Build(HttpMethod method, string path, Guid anonymousId)
    {
        var request = new HttpRequestMessage(method, path);
        request.Headers.Add(AnonymousIdHeader, anonymousId.ToString());

        return request;
    }
}
