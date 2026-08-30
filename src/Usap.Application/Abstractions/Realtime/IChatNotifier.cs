using Usap.Contracts.Chats;

namespace Usap.Application.Abstractions.Realtime;

public interface IChatNotifier
{
    Task MessagePublishedAsync(MessagePublished message, CancellationToken cancellationToken);
}
