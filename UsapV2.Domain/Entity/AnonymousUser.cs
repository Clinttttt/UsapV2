using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UsapV2.Domain.Entity;

namespace Usap.Shared.Entity
{
    public class AnonymousUser
    {
        public int Id { get; set; }
        public string anonymous_id { get; set; } = default!;
        public int avatar_id { get; set; }
        public Avatar? avatar { get; set; }
    }
}
