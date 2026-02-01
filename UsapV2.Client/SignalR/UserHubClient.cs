using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;
using UsapV2.Client.SignalR;

namespace UsapV2.Shared.SignalR
{
 
    public class UserHubClient : HubBaseClient
    {
        private string? _currentAnonId;

        public UserHubClient(ILogger<UserHubClient> ilogger) : base(ilogger)
        {
        }

        public async Task UserInitializeAsync(string anonId)
        {
            _currentAnonId = anonId;
            await InitializeAsync("/hubs/user", anonId);
        }

        public async Task FindingAsync()
        {

            _ilogger.LogInformation($"Calling FindingAsync for {_currentAnonId}");
            await _hubConnection!.InvokeAsync("FindingAsync");
        }

  
        public async Task FoundMatch(string anonymousId)
        {
            _ilogger.LogInformation($"Calling FoundMatch with target: {anonymousId}");
            await _hubConnection!.InvokeAsync("FoundMatch", anonymousId);
        }

        public async Task DisplayAllUser()

            => await _hubConnection!.InvokeAsync("DisplayAllUser");

        public async Task StopSearching()
        {
            if (_hubConnection is null)
            {
                _ilogger.LogInformation("StopSearching: Hub connection is null");
                return;
            }

            if (_hubConnection.State != HubConnectionState.Connected)
            {
                _ilogger.LogInformation($"StopSearching: Hub not connected (State: {_hubConnection.State})");
                return;
            }

            try
            {
                _ilogger?.LogInformation("Calling StopSearching");
                await _hubConnection.InvokeAsync("StopSearching");
            }
            catch (Exception ex)
            {
                _ilogger.LogInformation($"Error in StopSearching: {ex.Message}");
            }
        }

      
        public void Subscribe<T>(string method, Action<T> handler)
        {
            _ilogger.LogInformation($"Subscribing to {method} (sync handler)");
            _hubConnection!.On(method, handler);
        }

     
        public void Subscribe<T>(string method, Func<T, Task> handler)
        {
            _ilogger.LogInformation($"Subscribing to {method} (async handler)");
            _hubConnection!.On(method, handler);
        }
       
      
    }
}
