using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    /// <summary>
    /// TCP客户端链接状态
    /// </summary>
    public class ModelTcpClientStatue
    {
        /// <summary>
        /// 客户端主键
        /// </summary>
        public Guid KeyToClient { get; set; }

        /// <summary>
        /// 连接状态
        /// </summary>
        public bool ConnectStatue { get; set; }
    }
}
