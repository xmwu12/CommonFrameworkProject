using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public class ModelConfig
    {
        /// <summary>
        /// 服务器监听客户端实体类
        /// </summary>
        public ModelTcpConnectClient ServerConnectClient { get; set; } = new ModelTcpConnectClient();

        /// <summary>
        /// 服务器实体类集合
        /// </summary>
        public List<ModelTcpConnectServer> Servers = new List<ModelTcpConnectServer>();
    }
}
