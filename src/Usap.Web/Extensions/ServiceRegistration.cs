using Microsoft.Extensions.Options;
using Usap.Web.Options;
using Usap.Web.Realtime;
using Usap.Web.Services;

namespace Usap.Web.Extensions;

internal static class ServiceRegistration
{
    public static IServiceCollection AddUsapWeb(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRazorComponents().AddInteractiveServerComponents();

        services.AddHttpContextAccessor();

        services.AddOptions<UsapApiOptions>()
            .Bind(configuration.GetSection(UsapApiOptions.SectionName))
            .Validate(options => Uri.IsWellFormedUriString(options.BaseUrl, UriKind.Absolute))
            .ValidateOnStart();

        services.AddHttpClient<IUsapApiClient, UsapApiClient>((provider, client) =>
        {
            var options = provider.GetRequiredService<IOptions<UsapApiOptions>>().Value;

            client.BaseAddress = new Uri(options.BaseUrl);
        });

        services.AddScoped<UsapHubClient>();

        return services;
    }
}
