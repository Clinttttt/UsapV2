using System.Security.AccessControl;
using UsapV2.Client.Interfaces;
using UsapV2.Domain.DTO;
using UsapV2.Shared.Common;

namespace UsapV2.Client.Services
{
    public class UsapApiServices : IUsapApiServices
    {
        public HttpClient _http;
        public UsapApiServices(HttpClient http)
        {
            _http = http;
        }
        public async Task CreateChat(MessageRequestDto request)
        {
            var response = await _http.PostAsJsonAsync("api/Usap/CreateChat", request);
            response.EnsureSuccessStatusCode();
        }
        public async Task<Result<List<AnonymousDto>>?> GetListingAnonymous()
        {
            var response = await _http.GetAsync("api/Usap/GetListingAnonymous");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Result<List<AnonymousDto>>>();
        }
        public async Task<ChatDetailsDto?> GetListing(string match_id)
        {
            var response = await _http.GetAsync($"api/Usap/GetListingChat?match_id={match_id}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ChatDetailsDto>();
        }



    }
}
