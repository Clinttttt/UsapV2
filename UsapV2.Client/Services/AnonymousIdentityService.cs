using Microsoft.EntityFrameworkCore;
using System.Threading;
using Usap.Shared.Data;
using Usap.Shared.Entity;

public class AnonymousIdentityService
{
    private readonly IHttpContextAccessor _http;
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private string? _cachedId;

    public AnonymousIdentityService(IHttpContextAccessor http, IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _http = http;
        _dbFactory = dbFactory;
    }

    public async Task<string?> GetOrCreate(CancellationToken cancellationToken = default!)
    {
        if (_cachedId != null) return _cachedId;

        var context = _http.HttpContext;
        if (context == null) return null;
        if (context.Items.TryGetValue("anon_id", out var cached) && cached is string id)
        {
            _cachedId = id;
            return _cachedId;
        }
        if (!context.Request.Cookies.TryGetValue("anon_id", out var anony_id))
            return null;
       
        _cachedId = anony_id;
        return _cachedId;
    }

    public async Task CreateAvatarAsync(CancellationToken cancellationToken = default!)
    {
        var anony_id = await GetOrCreate();
        if (anony_id is null) return;
        Console.WriteLine($"anonyni:{anony_id}");
        using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var find_if_exist = await db.users.AsNoTracking().AnyAsync(s => s.anonymous_id == anony_id);

        if (!find_if_exist)
        {
            var entity = new AnonymousUser
            {
                anonymous_id = anony_id,
                avatar_id = Random.Shared.Next(1, 11)
            };
            db.users.Add(entity);
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}