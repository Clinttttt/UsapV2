using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UsapV2.Domain.Entity;

namespace Usap.Shared.Entity
{
    public class MatchSession
    {
        public int Id { get; set; }
        public string? match_id { get; set; }
        public DateTime started_at { get; set; }
        public string? current_user { get; set; }
        public string? other_user { get; set; }
        public bool is_active { get; set; }
        public int avatar_id { get; set; }
        public ICollection<ChatMessage> chat_list { get; set; } = new List<ChatMessage>();
        public Avatar? avatar { get; set; } 
    }
}
