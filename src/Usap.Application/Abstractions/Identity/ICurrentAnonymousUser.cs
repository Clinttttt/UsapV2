namespace Usap.Application.Abstractions.Identity;

public interface ICurrentAnonymousUser
{
    Guid? Id { get; }
}
