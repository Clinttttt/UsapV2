using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Usap.Shared.Entity
{
    public class AnonymousUser
    {
        public int Id { get; set; }
        public string anonymous_id { get; set; } = default!;
  
    }
}
