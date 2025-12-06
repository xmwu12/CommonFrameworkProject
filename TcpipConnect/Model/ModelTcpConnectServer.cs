using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Config;

namespace TcpipConnect
{
    /// <summary>
    /// TCP/IP服务器实体类
    /// </summary>
    public class ModelTcpConnectServer
    {
        /// <summary>
        /// 主键
        /// </summary>
        public Guid  MainKey { get; set; }

        /// <summary>
        /// 服务器IP
        /// </summary>
        public string Ip { get; set; }

        /// <summary>
        /// 服务器端口号
        /// </summary>
        public int  Dst { get; set; }

        /// <summary>
        /// 服务器名称
        /// </summary>
        public string SeverName { get; set; }

        /// <summary>
        /// 是否链接客户端
        /// </summary>
        public bool  IsConnect { get; set; }

        /// <summary>
        /// 深拷贝
        /// </summary>
        /// <returns></returns>
        public ModelTcpConnectServer Clone()
        {
            JsonSerializeCtrl<ModelTcpConnectServer> jsonSer = new JsonSerializeCtrl<ModelTcpConnectServer>();//序列化
            var se = jsonSer.Serialize(this);//序列化
            JsonDeSerializeCtrl<ModelTcpConnectServer> jsonDeSer = new JsonDeSerializeCtrl<ModelTcpConnectServer>();//反序列化
            var g = jsonDeSer.DeSerialize(se);//序列化
            return g;
        }

    }
}
