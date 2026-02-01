using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsapV2.Domain.DTO
{
    public class ChatDto
    {
        public string? content { get; set; }
        public DateTime created_at { get; set; }
        public bool is_current_anonymous { get; set; }
    }
}
