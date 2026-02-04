using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UsapV2.Domain.DTO;
using UsapV2.Shared.Common;

namespace Usap.Shared.Interface
{
    public interface IRespository
    {
        Task CreateChat(MessageRequestDto request,string anonymous_id, CancellationToken cancellationToken);
        Task<ChatDetailsDto> GetListingChat(string match_id, string anonymous_id);
        Task<Result<List<AnonymousDto>>> GetListingAnonymous(string anonymous_id);
    }
}
