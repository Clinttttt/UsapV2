using Microsoft.AspNetCore.SignalR.Client;
using UsapV2.Client.SignalR;

namespace UsapV2.Shared.SignalR
{
    public class UserHubClient : HubBaseClient
    {
        private string? _currentAnonId;


        public async Task UserInitializeAsync(string anonId)
        {
            _currentAnonId = anonId;
            await InitializeAsync("/hubs/user", anonId);
        }

        public async Task FindingAsync()
        {
            Console.WriteLine($"Calling FindingAsync for {_currentAnonId}");
            await _hubConnection!.InvokeAsync("FindingAsync");
        }

        public async Task FoundMatch(string anonymousId)
        {
            Console.WriteLine($"Calling FoundMatch with target: {anonymousId}");
            await _hubConnection!.InvokeAsync("FoundMatch", anonymousId);
        }

        public async Task DisplayAllUser()
            => await _hubConnection!.InvokeAsync("DisplayAllUser");

        public async Task StopSearching()
        {
            if (_hubConnection is null)
            {
                Console.WriteLine("StopSearching: Hub connection is null");
                return;
            }

            if (_hubConnection.State != HubConnectionState.Connected)
            {
                Console.WriteLine($"StopSearching: Hub not connected (State: {_hubConnection.State})");
                return;
            }

            try
            {
                Console.WriteLine("Calling StopSearching");
                await _hubConnection.InvokeAsync("StopSearching");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in StopSearching: {ex.Message}");
            }
        }

      
        public void Subscribe<T>(string method, Action<T> handler)
        {
            Console.WriteLine($"Subscribing to {method} (sync handler)");
            _hubConnection!.On(method, handler);
        }

     
        public void Subscribe<T>(string method, Func<T, Task> handler)
        {
            Console.WriteLine($"Subscribing to {method} (async handler)");
            _hubConnection!.On(method, handler);
        }
    }
}
