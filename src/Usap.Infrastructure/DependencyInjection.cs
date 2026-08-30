using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Usap.Application.Abstractions.Data;
using Usap.Application.Abstractions.Presence;
using Usap.Infrastructure.Persistence;
using Usap.Infrastructure.Presence;

namespace Usap.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Database")));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        services.AddSingleton<IPresenceTracker, InMemoryPresenceTracker>();

        return services;
    }
}
