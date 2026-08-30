using Usap.Domain.Abstractions;

namespace Usap.Domain.Users;

public static class AnonymousUserErrors
{
    public static readonly Error NotIdentified = Error.Unauthorized(
        "anonymous_user.not_identified",
        "No anonymous identity was supplied with the request.");

    public static readonly Error NotFound = Error.NotFound(
        "anonymous_user.not_found",
        "The anonymous user was not found.");
}
