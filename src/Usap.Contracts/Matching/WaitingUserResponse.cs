using Usap.Contracts.Users;

namespace Usap.Contracts.Matching;

public sealed record WaitingUserResponse(Guid AnonymousId, AvatarResponse Avatar);
