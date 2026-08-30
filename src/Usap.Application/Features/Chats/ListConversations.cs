using Microsoft.EntityFrameworkCore;
using Usap.Application.Abstractions.Data;
using Usap.Application.Abstractions.Identity;
using Usap.Contracts.Chats;
using Usap.Contracts.Users;
using Usap.Domain.Abstractions;
using Usap.Domain.Users;

namespace Usap.Application.Features.Chats;

public static class ListConversations
{
    public sealed class Handler(IApplicationDbContext context, ICurrentAnonymousUser currentUser)
    {
        public async Task<Result<IReadOnlyList<ConversationSummaryResponse>>> Handle(
            CancellationToken cancellationToken)
        {
            if (currentUser.Id is not { } anonymousId)
            {
                return Result<IReadOnlyList<ConversationSummaryResponse>>.Failure(
                    AnonymousUserErrors.NotIdentified);
            }

            var matches = await context.MatchSessions
                .AsNoTracking()
                .Where(match => match.InitiatorId == anonymousId || match.ParticipantId == anonymousId)
                .OrderByDescending(match => match.StartedAt)
                .Select(match => new
                {
                    match.Id,
                    CounterpartId = match.InitiatorId == anonymousId
                        ? match.ParticipantId
                        : match.InitiatorId,
                    LastMessage = match.Messages
                        .OrderByDescending(message => message.CreatedAt)
                        .Select(message => message.Content)
                        .FirstOrDefault(),
                    LastMessageAt = match.Messages
                        .OrderByDescending(message => message.CreatedAt)
                        .Select(message => (DateTime?)message.CreatedAt)
                        .FirstOrDefault()
                })
                .ToListAsync(cancellationToken);

            var counterpartIds = matches
                .Select(match => match.CounterpartId)
                .Distinct()
                .ToList();

            var avatars = await context.AnonymousUsers
                .AsNoTracking()
                .Where(user => counterpartIds.Contains(user.Id))
                .Select(user => new
                {
                    user.Id,
                    Avatar = new AvatarResponse(
                        user.Avatar!.Name,
                        user.Avatar.Symbol,
                        user.Avatar.GradientStart,
                        user.Avatar.GradientEnd)
                })
                .ToDictionaryAsync(user => user.Id, user => user.Avatar, cancellationToken);

            var conversations = matches
                .Where(match => avatars.ContainsKey(match.CounterpartId))
                .Select(match => new ConversationSummaryResponse(
                    match.Id,
                    avatars[match.CounterpartId],
                    match.LastMessage,
                    match.LastMessageAt))
                .ToList();

            return Result<IReadOnlyList<ConversationSummaryResponse>>.Success(conversations);
        }
    }
}
