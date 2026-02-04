using UsapV2.Domain.DTO;
using UsapV2.Shared.Common;

namespace UsapV2.Client.Interfaces
{
    public interface IUsapApiServices
    {
        Task CreateChat(MessageRequestDto request);
        Task<ChatDetailsDto?> GetListing(string match_id);
        Task<Result<List<AnonymousDto>>?> GetListingAnonymous();


    }
}
