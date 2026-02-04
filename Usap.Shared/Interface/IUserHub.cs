using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsapV2.Shared.Interface
{
    public interface IUserHub
    {
        Task SendMessageAsync(string content);
    }
}
