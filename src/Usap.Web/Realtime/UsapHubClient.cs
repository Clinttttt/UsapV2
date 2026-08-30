using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Options;
using Usap.Contracts.Chats;
using Usap.Contracts.Matching;
using Usap.Web.Options;

namespace Usap.Web.Realtime;

public sealed class UsapHubClient(
    IOptions<UsapApiOptions> options,
    ILogger<UsapHubClient> logger) : IAsyncDisposable
{
    private readonly UsapApiOptions _options = options.Value;
    private HubConnection? _connection;

    public bool IsConnected => _connection?.State is HubConnectionState.Connected;

    public async Task ConnectAsync(Guid anonymousId, CancellationToken cancellationToken = default)
    {
        if (_connection is not null)
        {
            return;
        }

        var url = new UriBuilder(new Uri(new Uri(_options.BaseUrl), _options.UserHubPath))
        {
            Query = $"anonId={Uri.EscapeDataString(anonymousId.ToString())}"
        }.Uri;

        _connection = new HubConnectionBuilder()
            .WithUrl(url)
            .WithAutomaticReconnect()
            .Build();

        await _connection.StartAsync(cancellationToken);

        logger.LogInformation(
            "Connected to the user hub as {AnonymousId} with connection {ConnectionId}",
            anonymousId,
            _connection.ConnectionId);
    }

    public IDisposable OnWaitingUsers(Func<IReadOnlyList<WaitingUserResponse>, Task> handler) =>
        Required().On("ReceiveWaitingUsers", handler);

    public IDisposable OnMatch(Func<Guid, Task> handler) =>
        Required().On("ReceiveMatch", handler);

    public IDisposable OnMessage(Func<MessagePublished, Task> handler) =>
        Required().On("ReceiveMessage", handler);

    public IDisposable OnOnlineCount(Func<int, Task> handler) =>
        Required().On("ReceiveOnlineCount", handler);

    public Task JoinQueueAsync() => Invoke("JoinQueueAsync");

    public Task LeaveQueueAsync() => Invoke("LeaveQueueAsync");

    public Task SelectWaitingUserAsync(Guid targetAnonymousId) =>
        Invoke("SelectWaitingUserAsync", targetAnonymousId);

    public Task JoinConversationAsync(Guid matchId) => Invoke("JoinConversationAsync", matchId);

    public Task LeaveConversationAsync(Guid matchId) => Invoke("LeaveConversationAsync", matchId);

    public async ValueTask DisposeAsync()
    {
        if (_connection is null)
        {
            return;
        }

        await _connection.DisposeAsync();
        _connection = null;
    }

    private HubConnection Required() =>
        _connection ?? throw new InvalidOperationException(
            "The hub connection must be started before it is used.");

    private async Task Invoke(string method, params object?[] arguments)
    {
        if (_connection is null || _connection.State is not HubConnectionState.Connected)
        {
            logger.LogWarning("Skipped hub call {Method} because the connection is not ready", method);
            return;
        }

        try
        {
            await _connection.InvokeCoreAsync(method, arguments);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Hub call {Method} failed", method);
        }
    }
}
