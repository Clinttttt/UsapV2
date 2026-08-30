using Usap.Api.Endpoints.Chats;
using Usap.Api.Endpoints.Identity;
using Usap.Api.Extensions;
using Usap.Api.Hubs;
using Usap.Application;
using Usap.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapIdentityEndpoints();
app.MapChatEndpoints();
app.MapHub<UserHub>("/hubs/user");

app.Run();
