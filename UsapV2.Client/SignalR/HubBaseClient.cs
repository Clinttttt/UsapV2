
using Microsoft.AspNetCore.SignalR.Client;

namespace UsapV2.Client.SignalR
{
    public abstract class HubBaseClient
    {
        protected HubConnection? _hubConnection;
        private readonly string ApiUrl = "https://localhost:7219";




     
        protected async Task InitializeAsync(string hub_relative_path, string? anonId = null)
        {
            var hub = $"{ApiUrl.TrimEnd('/')}/{hub_relative_path.TrimStart('/')}";


            if (!string.IsNullOrEmpty(anonId))
            {
                hub += $"?anonId={Uri.EscapeDataString(anonId)}";
            }

            Console.WriteLine($"Connecting to hub: {hub}");

            _hubConnection = new HubConnectionBuilder()
                .WithUrl(hub)
                .WithAutomaticReconnect()
                .Build();

            try
            {
                await _hubConnection.StartAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("SignalR StartAsync failed: " + ex.ToString());
                throw;
            }

            Console.WriteLine($"Hub connection established. ConnectionId: {_hubConnection.ConnectionId}");
        }


    }
}
