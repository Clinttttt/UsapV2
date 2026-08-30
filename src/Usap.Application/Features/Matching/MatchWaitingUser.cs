using Microsoft.EntityFrameworkCore;
using Usap.Application.Abstractions.Data;
using Usap.Application.Abstractions.Presence;
using Usap.Domain.Abstractions;
using Usap.Domain.Matching;

namespace Usap.Application.Features.Matching;

public static class MatchWaitingUser
{
    public sealed record Command(string ConnectionId, Guid TargetAnonymousId);

    public sealed record Response(Guid MatchId, string InitiatorConnectionId, string ParticipantConnectionId);

    public sealed class Handler(
        IApplicationDbContext context,
        IPresenceTracker presence,
        TimeProvider timeProvider)
    {
        public async Task<Result<Response>> Handle(Command command, CancellationToken cancellationToken)
        {
            var initiator = presence.Find(command.ConnectionId);

            if (initiator is null || !initiator.IsSearching)
            {
                return Result<Response>.Failure(MatchErrors.CallerNotWaiting);
            }

            if (initiator.AnonymousId == command.TargetAnonymousId)
            {
                return Result<Response>.Failure(MatchErrors.SelfMatch);
            }

            var target = presence.FindWaiting(command.TargetAnonymousId);

            if (target is null)
            {
                return Result<Response>.Failure(MatchErrors.TargetUnavailable);
            }

            var existing = await context.MatchSessions
                .FirstOrDefaultAsync(
                    match =>
                        (match.InitiatorId == initiator.AnonymousId && match.ParticipantId == target.AnonymousId) ||
                        (match.InitiatorId == target.AnonymousId && match.ParticipantId == initiator.AnonymousId),
                    cancellationToken);

            var matchId = existing?.Id;

            if (existing is null)
            {
                var session = MatchSession.Start(
                    initiator.AnonymousId,
                    target.AnonymousId,
                    timeProvider.GetUtcNow().UtcDateTime);

                if (session.IsFailure)
                {
                    return Result<Response>.Failure(session.Error!);
                }

                context.MatchSessions.Add(session.Value);
                await context.SaveChangesAsync(cancellationToken);

                matchId = session.Value.Id;
            }

            presence.Pair(initiator.ConnectionId, target.ConnectionId, matchId!.Value);

            return Result<Response>.Success(
                new Response(matchId.Value, initiator.ConnectionId, target.ConnectionId));
        }
    }
}
