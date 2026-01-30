using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Usap.Shared.Entity
{
    public class ChatMessage
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string match_id { get; set; } = default!;
        public string sender_anonymous_id { get; set; } = default!;
        public string content { get; set; } = default!;
        public DateTime sent_at { get; set; } = DateTime.UtcNow;
      
        public bool is_mine { get; set; }
    }

}
