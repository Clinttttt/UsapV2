using Microsoft.EntityFrameworkCore;
using Usap.Application.Abstractions.Data;
using Usap.Application.Abstractions.Identity;
using Usap.Application.Abstractions.Realtime;
using Usap.Contracts.Chats;
using Usap.Domain.Abstractions;
using Usap.Domain.Chats;
using Usap.Domain.Matching;
using Usap.Domain.Users;

namespace Usap.Application.Features.Chats;

public static class SendMessage
{
    public sealed record Command(Guid MatchId, string Content);

    public sealed class Handler(
        IApplicationDbContext context,
        ICurrentAnonymousUser currentUser,
        IChatNotifier notifier,
        TimeProvider timeProvider)
    {
        public async Task<Result> Handle(Command command, CancellationToken cancellationToken)
        {
            if (currentUser.Id is not { } senderId)
            {
                return Result.Failure(AnonymousUserErrors.NotIdentified);
            }

            var session = await context.MatchSessions
                .AsNoTracking()
                .FirstOrDefaultAsync(match => match.Id == command.MatchId, cancellationToken);

            if (session is null)
            {
                return Result.Failure(MatchErrors.NotFound);
            }

            if (!session.Includes(senderId))
            {
                return Result.Failure(MatchErrors.NotAParticipant);
            }

            var message = ChatMessage.Create(
                session.Id,
                senderId,
                command.Content,
                timeProvider.GetUtcNow().UtcDateTime);

            if (message.IsFailure)
            {
                return Result.Failure(message.Error!);
            }

            context.ChatMessages.Add(message.Value);
            await context.SaveChangesAsync(cancellationToken);

            await notifier.MessagePublishedAsync(
                new MessagePublished(
                    session.Id,
                    senderId,
                    message.Value.Content,
                    message.Value.CreatedAt),
                cancellationToken);

            return Result.Success();
        }
    }
}
