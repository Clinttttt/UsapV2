using Usap.Domain.Abstractions;

namespace Usap.Domain.Matching;

public static class MatchErrors
{
    public static readonly Error SelfMatch = Error.Validation(
        "match.self_match",
        "A user cannot be matched with themselves.");

    public static readonly Error NotFound = Error.NotFound(
        "match.not_found",
        "The match session was not found.");

    public static readonly Error NotAParticipant = Error.Forbidden(
        "match.not_a_participant",
        "The caller does not take part in this match session.");

    public static readonly Error TargetUnavailable = Error.Conflict(
        "match.target_unavailable",
        "The selected user is no longer waiting for a match.");

    public static readonly Error CallerNotWaiting = Error.Conflict(
        "match.caller_not_waiting",
        "The caller is not registered as waiting for a match.");
}
