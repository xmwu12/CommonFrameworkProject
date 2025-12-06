using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public interface IUserGetConfig<T>
    {
        T GetConfig();
        string GetPath();
    }
}
