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
        public string MatchId { get; set; } = default!;
        public DateTime StartedAt { get; set; }
        public string? CurrentUser { get; set; }
        public string? OtherUser { get; set; }
        public bool IsActive { get; set; }
    }
}
