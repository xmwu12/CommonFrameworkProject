using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    /// <summary>
    /// TCP/IP客户端实体类
    /// </summary>
    public class ModelTcpConnectClient
    {
        /// <summary>
        /// 客户端IP地址
        /// </summary>
        public string  Ip { get; set; }

        /// <summary>
        /// 客户端端口号
        /// </summary>
        public int Dst { get; set; }
    }
}
