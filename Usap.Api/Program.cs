using Usap.Shared;
using Usap.Shared.Data;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<ApplicationDbContext>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSharedService(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddSignalR(options =>
{
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(60);
    options.HandshakeTimeout = TimeSpan.FromSeconds(30);
    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
    options.MaximumReceiveMessageSize = 102400000;
});


builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient", policy =>
    {
        policy
             .WithOrigins("https://localhost:7285")
             .AllowAnyHeader()
             .AllowAnyMethod()
             .AllowCredentials();
    });
});
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseCors("AllowClient");      
app.UseHttpsRedirection();        
app.UseAuthorization();
app.MapControllers();
app.MapHub<UserHub>("/hubs/user");
app.Run();