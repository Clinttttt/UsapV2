using Microsoft.EntityFrameworkCore;
using Usap.Application.Abstractions.Data;
using Usap.Application.Abstractions.Presence;
using Usap.Contracts.Matching;
using Usap.Contracts.Users;

namespace Usap.Application.Features.Matching;

public static class ListWaitingUsers
{
    public sealed class Handler(IApplicationDbContext context, IPresenceTracker presence)
    {
        public async Task<IReadOnlyList<WaitingUserResponse>> Handle(CancellationToken cancellationToken)
        {
            var waitingIds = presence.Waiting()
                .Select(entry => entry.AnonymousId)
                .Distinct()
                .ToList();

            if (waitingIds.Count == 0)
            {
                return [];
            }

            return await context.AnonymousUsers
                .AsNoTracking()
                .Where(user => waitingIds.Contains(user.Id))
                .Select(user => new WaitingUserResponse(
                    user.Id,
                    new AvatarResponse(
                        user.Avatar!.Name,
                        user.Avatar.Symbol,
                        user.Avatar.GradientStart,
                        user.Avatar.GradientEnd)))
                .ToListAsync(cancellationToken);
        }
    }
}
