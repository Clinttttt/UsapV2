using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;
using Usap.Shared.Entity;

namespace UsapV2.Domain.Entity
{
    public class Avatar
    {
        public int Id { get; set; }
        public string? name { get; set; }
        public string? avatar { get; set; }
        public string? gradient_start { get; set; }
        public string? gradient_end { get; set; }
        public ICollection<MatchSession>? match_sessions { get; set; }
    }
}
