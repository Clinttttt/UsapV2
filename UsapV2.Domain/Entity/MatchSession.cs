using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public ICollection<ChatMessage> chat_list { get; set; } = new List<ChatMessage>();
    }
}
