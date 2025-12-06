using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    /// <summary>
    /// 基础通讯接口
    /// </summary>
    public  interface ICommunicateBase
    {
        /// <summary>
        /// 数据发送
        /// </summary>
        /// <param name="data"></param>
        void Send(string data);
    }
}
