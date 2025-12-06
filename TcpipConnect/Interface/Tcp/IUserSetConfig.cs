using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public interface IUserSetConfig<T>
    {
        void SetConfig(T t, string severIp, string severDst);
    }
}
