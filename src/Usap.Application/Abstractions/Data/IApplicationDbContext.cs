using Microsoft.EntityFrameworkCore;
using Usap.Domain.Chats;
using Usap.Domain.Matching;
using Usap.Domain.Users;

namespace Usap.Application.Abstractions.Data;

public interface IApplicationDbContext
{
    DbSet<AnonymousUser> AnonymousUsers { get; }

    DbSet<Avatar> Avatars { get; }

    DbSet<MatchSession> MatchSessions { get; }

    DbSet<ChatMessage> ChatMessages { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
