using Microsoft.EntityFrameworkCore;
using Usap.Application.Abstractions.Data;
using Usap.Application.Abstractions.Identity;
using Usap.Domain.Abstractions;
using Usap.Domain.Users;

namespace Usap.Application.Features.Identity;

public static class EnsureAnonymousUser
{
    public sealed class Handler(
        IApplicationDbContext context,
        ICurrentAnonymousUser currentUser,
        TimeProvider timeProvider)
    {
        public async Task<Result> Handle(CancellationToken cancellationToken)
        {
            if (currentUser.Id is not { } anonymousId)
            {
                return Result.Failure(AnonymousUserErrors.NotIdentified);
            }

            var alreadyRegistered = await context.AnonymousUsers
                .AsNoTracking()
                .AnyAsync(user => user.Id == anonymousId, cancellationToken);

            if (alreadyRegistered)
            {
                return Result.Success();
            }

            var user = AnonymousUser.Create(
                anonymousId,
                AvatarCatalog.PickRandomId(),
                timeProvider.GetUtcNow().UtcDateTime);

            context.AnonymousUsers.Add(user);
            await context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
