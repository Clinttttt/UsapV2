using Usap.Web.Components;
using Usap.Web.Extensions;
using Usap.Web.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddUsapWeb(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.UseMiddleware<AnonymousCookieMiddleware>();

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
