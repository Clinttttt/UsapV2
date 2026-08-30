using Microsoft.EntityFrameworkCore;
using Usap.Application.Abstractions.Data;
using Usap.Domain.Chats;
using Usap.Domain.Matching;
using Usap.Domain.Users;

namespace Usap.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<AnonymousUser> AnonymousUsers => Set<AnonymousUser>();

    public DbSet<Avatar> Avatars => Set<Avatar>();

    public DbSet<MatchSession> MatchSessions => Set<MatchSession>();

    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
}
