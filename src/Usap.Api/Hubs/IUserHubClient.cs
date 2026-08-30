using Usap.Contracts.Chats;
using Usap.Contracts.Matching;

namespace Usap.Api.Hubs;

public interface IUserHubClient
{
    Task ReceiveWaitingUsers(IReadOnlyList<WaitingUserResponse> waitingUsers);

    Task ReceiveMatch(Guid matchId);

    Task ReceiveMessage(MessagePublished message);

    Task ReceiveOnlineCount(int onlineCount);
}
