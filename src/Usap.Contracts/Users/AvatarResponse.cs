namespace Usap.Contracts.Users;

public sealed record AvatarResponse(
    string Name,
    string Symbol,
    string GradientStart,
    string GradientEnd);
