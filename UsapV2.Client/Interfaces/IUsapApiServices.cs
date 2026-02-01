using UsapV2.Domain.DTO;

namespace UsapV2.Client.Interfaces
{
    public interface IUsapApiServices
    {
        Task CreateChat(MessageRequestDto request);
        Task<ChatDetailsDto?> GetListing(string match_id);
   
    }
}
