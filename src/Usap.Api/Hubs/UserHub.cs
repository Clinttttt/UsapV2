using Microsoft.AspNetCore.SignalR;
using Usap.Application.Abstractions.Presence;
using Usap.Application.Features.Matching;

namespace Usap.Api.Hubs;

public sealed class UserHub(
    IPresenceTracker presence,
    JoinQueue.Handler joinQueue,
    LeaveQueue.Handler leaveQueue,
    ListWaitingUsers.Handler listWaitingUsers,
    MatchWaitingUser.Handler matchWaitingUser,
    ILogger<UserHub> logger) : Hub<IUserHubClient>
{
    private const string AnonymousIdQueryKey = "anonId";

    public override async Task OnConnectedAsync()
    {
        if (TryGetAnonymousId(out var anonymousId))
        {
            presence.Connect(Context.ConnectionId, anonymousId);
            await BroadcastPresenceAsync();
            await base.OnConnectedAsync();
            return;
        }

        logger.LogWarning(
            "Rejected hub connection {ConnectionId} without a valid anonymous identity",
            Context.ConnectionId);

        Context.Abort();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        presence.Disconnect(Context.ConnectionId);
        await BroadcastPresenceAsync();
        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinQueueAsync()
    {
        if (!TryGetAnonymousId(out var anonymousId))
        {
            return;
        }

        joinQueue.Handle(new JoinQueue.Command(anonymousId, Context.ConnectionId));
        await BroadcastPresenceAsync();
    }

    public async Task LeaveQueueAsync()
    {
        leaveQueue.Handle(new LeaveQueue.Command(Context.ConnectionId));
        await BroadcastPresenceAsync();
    }

    public async Task SelectWaitingUserAsync(Guid targetAnonymousId)
    {
        var result = await matchWaitingUser.Handle(
            new MatchWaitingUser.Command(Context.ConnectionId, targetAnonymousId),
            Context.ConnectionAborted);

        if (result.IsFailure)
        {
            logger.LogInformation(
                "Match attempt from {ConnectionId} failed with {ErrorCode}",
                Context.ConnectionId,
                result.Error!.Code);

            return;
        }

        var match = result.Value;

        await Clients.Client(match.InitiatorConnectionId).ReceiveMatch(match.MatchId);
        await Clients.Client(match.ParticipantConnectionId).ReceiveMatch(match.MatchId);
        await BroadcastPresenceAsync();
    }

    public Task JoinConversationAsync(Guid matchId) =>
        Groups.AddToGroupAsync(Context.ConnectionId, ConversationGroup.For(matchId));

    public Task LeaveConversationAsync(Guid matchId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, ConversationGroup.For(matchId));

    private async Task BroadcastPresenceAsync()
    {
        var waitingUsers = await listWaitingUsers.Handle(CancellationToken.None);

        await Clients.All.ReceiveWaitingUsers(waitingUsers);
        await Clients.All.ReceiveOnlineCount(presence.ConnectionCount);
    }

    private bool TryGetAnonymousId(out Guid anonymousId)
    {
        var raw = Context.GetHttpContext()?.Request.Query[AnonymousIdQueryKey].ToString();

        return Guid.TryParse(raw, out anonymousId);
    }
}
