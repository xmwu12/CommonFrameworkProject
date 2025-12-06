using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public class TcpipServer
    {
        /// <summary>
        /// 委托监视开始使用
        /// </summary>
        /// <param name="msg"></param>
        public delegate void DelegateMonitorStart(DateTime time);
        /// <summary>
        /// 有委托客户端连接
        /// </summary>
        /// <param name="keys"></param>
        public delegate void HasClientToConnectEventHandler(Dictionary<string, Socket> keys, string ip, DateTime time);
        /// <summary>
        /// 委托客户端断开连接
        /// </summary>
        /// <param name="keys"></param>
        public delegate void ClientToDisConnectEventHandler(Dictionary<string, Socket> keys, string ip, DateTime time);
        /// <summary>
        /// 委托接收数据
        /// </summary>
        /// <param name="data"></param>
        public delegate void ReceiveDataEventHandler(string data, string ip, DateTime time);
        /// <summary>
        /// 已发送数据委托
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="time"></param>
        public delegate void DelegateSendData(string msg, string client, DateTime time);


        /// <summary>
        /// 服务端TCPIP接口
        /// </summary>
        public interface ICommunicatTcpipServer
        {
            /// <summary>
            /// 存储已连接的客户端的泛型集合
            /// </summary>
            Dictionary<string, Socket> SocketList { get; set; }

            /// <summary>
            /// 监视开启
            /// </summary>
            bool IsMonitorOpen { get; set; }
            /// <summary>
            /// 服务器IP
            /// </summary>
            string ServerIp { get; set; }
            /// <summary>
            /// 服务器端口号
            /// </summary>
            int Dstport { get; set; }
            /// <summary>
            /// 缓冲区尺寸
            /// </summary>
            int ReceiveBufferSize { get; set; }


            /// <summary>
            /// 客户端已连接事件
            /// </summary>
            event HasClientToConnectEventHandler HasClientToConnectEvent;
            /// <summary>
            /// 客户端断开连接事件
            /// </summary>
            event ClientToDisConnectEventHandler ClientToDisConnectEvent;
            /// <summary>
            /// 接收数据事件
            /// </summary>
            event ReceiveDataEventHandler ReceiveDataEvent;
            /// <summary>
            /// 监视开
            /// </summary>
            ModelErr MonitorOpen(string ip, int dstPort, DelegateMonitorStart monitorStart);
            /// <summary>
            /// 监视关
            /// </summary>
            ModelErr MonitorClose();
            /// <summary>
            /// 数据发送
            /// </summary>
            /// <param name="data"></param>
            ModelErr Send(string msg, string client, DelegateSendData sendData);

        }
    }
}
