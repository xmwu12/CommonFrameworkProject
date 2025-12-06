using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public class TcipCilent
    {

        /// <summary>
        /// 有服务端连接
        /// </summary>
        /// <param name="keys"></param>
        public delegate void HasSeverToConnectEventHandler(ModelTcpConnectServer tcpConnectSever);
        /// <summary>
        /// 服务端断开
        /// </summary>
        /// <param name="keys"></param>
        public delegate void SeverToDisConnectEventHandler(ModelTcpConnectServer tcpConnectSever);
        /// <summary>
        /// 委托接收数据
        /// </summary>
        /// <param name="data"></param>
        public delegate void ReceiveDataEventHandler(ModelTcpConnectServer tcpConnectSever, string data);
        /// <summary>
        /// 委托错误
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="time"></param>
        public delegate void DelegateErr(ModelTcpConnectServer tcpConnectSever, ModelTcpClientStatue modelTcpClient);
        /// <summary>
        /// 客户端TCIIP接口
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public interface ICommunicatTcpipCilent
        {

            /// <summary>
            /// 有服务端连接
            /// </summary>
            /// <param name="keys"></param>
            event HasSeverToConnectEventHandler HasSeverToConnectEvent;
            /// <summary>
            /// 服务端断开
            /// </summary>
            /// <param name="keys"></param>
            event SeverToDisConnectEventHandler SeverToDisConnectEvent;
            /// <summary>
            /// 接收数据事件
            /// </summary>
            event ReceiveDataEventHandler ReceiveDataEvent;
            /// <summary>
            /// 错误触发时间
            /// </summary>
            event DelegateErr ErrEventHandler;
            /// <summary>
            /// 连接开
            /// </summary>
            void ConnectOpen(ModelTcpConnectServer modelTcpConnect, ModelTcpClientStatue modelTcpClient, ref Socket socket, ref Thread thread);
            /// <summary>
            /// 连接关
            /// </summary>
            void ConnectClose(ModelTcpConnectServer modelTcpConnect, ModelTcpClientStatue modelTcpClient, ref Socket socket, ref Thread thread);
            /// <summary>
            /// 数据发送
            /// </summary>
            /// <param name="data"></param>
            void Send(ModelTcpConnectServer modelTcpConnect, string data, Socket socket);
        }
    }
}
