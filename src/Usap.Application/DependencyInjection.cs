using Microsoft.Extensions.DependencyInjection;
using Usap.Application.Features.Chats;
using Usap.Application.Features.Identity;
using Usap.Application.Features.Matching;

namespace Usap.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);

        services.AddScoped<EnsureAnonymousUser.Handler>();

        services.AddScoped<SendMessage.Handler>();
        services.AddScoped<GetConversation.Handler>();
        services.AddScoped<ListConversations.Handler>();

        services.AddScoped<JoinQueue.Handler>();
        services.AddScoped<LeaveQueue.Handler>();
        services.AddScoped<ListWaitingUsers.Handler>();
        services.AddScoped<MatchWaitingUser.Handler>();

        return services;
    }
}
