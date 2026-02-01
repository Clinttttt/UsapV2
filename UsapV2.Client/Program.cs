using Usap.Shared;
using UsapV2.Client;
using UsapV2.Client.Components;
using UsapV2.Client.Services;
using UsapV2.Shared.SignalR;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.ClientInjection();
builder.Services.AddSharedService(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AnonymousIdentityService>();
builder.Services.AddScoped<UserHubClient>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAntiforgery();

app.UseMiddleware<AnonymousCookieMiddleware>();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
