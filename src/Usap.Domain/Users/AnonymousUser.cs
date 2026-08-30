namespace Usap.Domain.Users;

public sealed class AnonymousUser
{
    private AnonymousUser()
    {
    }

    public Guid Id { get; private set; }

    public int AvatarId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public Avatar? Avatar { get; private set; }

    public static AnonymousUser Create(Guid id, int avatarId, DateTime createdAt) =>
        new()
        {
            Id = id,
            AvatarId = avatarId,
            CreatedAt = createdAt
        };
}
