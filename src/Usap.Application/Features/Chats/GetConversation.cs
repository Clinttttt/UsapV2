using Microsoft.EntityFrameworkCore;
using Usap.Application.Abstractions.Data;
using Usap.Application.Abstractions.Identity;
using Usap.Contracts.Chats;
using Usap.Contracts.Users;
using Usap.Domain.Abstractions;
using Usap.Domain.Matching;
using Usap.Domain.Users;

namespace Usap.Application.Features.Chats;

public static class GetConversation
{
    public sealed record Query(Guid MatchId);

    public sealed class Handler(IApplicationDbContext context, ICurrentAnonymousUser currentUser)
    {
        public async Task<Result<ConversationResponse>> Handle(
            Query query,
            CancellationToken cancellationToken)
        {
            if (currentUser.Id is not { } anonymousId)
            {
                return Result<ConversationResponse>.Failure(AnonymousUserErrors.NotIdentified);
            }

            var session = await context.MatchSessions
                .AsNoTracking()
                .Where(match => match.Id == query.MatchId)
                .Select(match => new
                {
                    match.Id,
                    match.InitiatorId,
                    match.ParticipantId,
                    Messages = match.Messages
                        .OrderBy(message => message.CreatedAt)
                        .Select(message => new MessageResponse(
                            message.SenderId,
                            message.Content,
                            message.CreatedAt))
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (session is null)
            {
                return Result<ConversationResponse>.Failure(MatchErrors.NotFound);
            }

            if (session.InitiatorId != anonymousId && session.ParticipantId != anonymousId)
            {
                return Result<ConversationResponse>.Failure(MatchErrors.NotAParticipant);
            }

            var counterpartId = session.InitiatorId == anonymousId
                ? session.ParticipantId
                : session.InitiatorId;

            var counterpart = await context.AnonymousUsers
                .AsNoTracking()
                .Where(user => user.Id == counterpartId)
                .Select(user => new AvatarResponse(
                    user.Avatar!.Name,
                    user.Avatar.Symbol,
                    user.Avatar.GradientStart,
                    user.Avatar.GradientEnd))
                .FirstOrDefaultAsync(cancellationToken);

            if (counterpart is null)
            {
                return Result<ConversationResponse>.Failure(AnonymousUserErrors.NotFound);
            }

            return Result<ConversationResponse>.Success(
                new ConversationResponse(session.Id, counterpartId, counterpart, session.Messages));
        }
    }
}
