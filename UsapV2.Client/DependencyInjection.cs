using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Runtime.Intrinsics.Arm;
using Usap.Shared;
using Usap.Shared.Data;
using UsapV2.Client.Interfaces;
using UsapV2.Client.Services;
using UsapV2.Shared.SignalR;

namespace UsapV2.Client
{
    public static class DependencyInjection
    {
        public static IServiceCollection ClientInjection(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();

            services.AddScoped<AnonymousIdentityService>();

            services.AddScoped<UserHubClient>();

            services.AddDbContextFactory<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<CookieHandler>();

            services.AddHttpClient<IUsapApiServices, UsapApiServices>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7219");

            }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                UseCookies = true,
                CookieContainer = new System.Net.CookieContainer()
            }).AddHttpMessageHandler<CookieHandler>(); ;


            return services;
        }
    }
}
