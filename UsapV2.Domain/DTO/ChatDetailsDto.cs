using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsapV2.Domain.DTO
{
    public class ChatDetailsDto
    {
        public List<ChatDto> chat_list { get; set; } = new List<ChatDto>();
        public string? anonymous_id { get; set; }
    }
}
