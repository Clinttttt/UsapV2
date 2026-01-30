using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsapV2.Shared.Data.DTO
{
    public class QueuingDto
    {
        public string? anonymous_id { get; set; }
        public bool is_searching { get; set; }
        public bool? is_matched { get; set; }
        public string? current_match_id { get; set; }
    }
}
