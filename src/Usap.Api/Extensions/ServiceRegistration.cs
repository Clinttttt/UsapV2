using Usap.Api.Identity;
using Usap.Api.Middleware;
using Usap.Api.Realtime;
using Usap.Application.Abstractions.Identity;
using Usap.Application.Abstractions.Realtime;

namespace Usap.Api.Extensions;

internal static class ServiceRegistration
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentAnonymousUser, CurrentAnonymousUser>();
        services.AddScoped<IChatNotifier, SignalRChatNotifier>();

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        services.AddSignalR(options =>
        {
            options.ClientTimeoutInterval = TimeSpan.FromSeconds(60);
            options.HandshakeTimeout = TimeSpan.FromSeconds(30);
            options.KeepAliveInterval = TimeSpan.FromSeconds(15);
        });

        return services;
    }
}
