using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsapV2.Domain.DTO
{
    public class MessageRequestDto
    {
        public string match_id { get; set; } = default!;
        public string content { get; set; } = default!;
    }
}
