using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsapV2.Domain.DTO
{
    public class AnonymousDto
    {
        public string? match_id { get; set; }
        public string? last_message { get; set; }
        public bool is_online { get; set; }
        public TimeOnly last_active { get; set; }
        public AvatarDto? avatar { get; set; }
    }
}
