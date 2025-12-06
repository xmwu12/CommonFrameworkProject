using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public class TcpIpSocketServer : TcpipServer.ICommunicatTcpipServer
    {
        /// <summary>
        /// 声明套接字接口
        /// </summary>
        private static Socket _Socket;

        /// <summary>
        /// 监视开启
        /// </summary>
        public bool IsMonitorOpen { get; set; }

        /// <summary>
        /// 服务器IP
        /// </summary>
        public string ServerIp { get; set; }

        /// <summary>
        /// 服务器端口号
        /// </summary>
        public int Dstport { get; set; }

        private Dictionary<string, Socket> _socketList = new Dictionary<string, Socket>();
        /// <summary>
        /// 存储已连接的客户端的泛型集合
        /// </summary>
        public Dictionary<string, Socket> SocketList
        {
            get { return _socketList; }
            set { _socketList = value; }
        }

        private static int _ReceiveBufferSize = 100;
        /// <summary>
        /// 读取缓冲区尺寸
        /// </summary>
        public int ReceiveBufferSize
        {
            get { return _ReceiveBufferSize; }
            set { _ReceiveBufferSize = value; }
        }

        /// <summary>
        /// 有客户端连接事件
        /// </summary>
        public event TcpipServer.HasClientToConnectEventHandler HasClientToConnectEvent;

        /// <summary>
        /// 客户端断开连接事件
        /// </summary>
        public event TcpipServer.ClientToDisConnectEventHandler ClientToDisConnectEvent;

        /// <summary>
        /// 接收数据事件
        /// </summary>
        public event TcpipServer.ReceiveDataEventHandler ReceiveDataEvent;

        public TcpIpSocketServer()
        {

        }

        /// <summary>
        /// 监听开
        /// </summary>
        /// <param name="ip">IP地址</param>
        /// <param name="dstPort">端口号</param>
        /// <param name="delegateMonitor">监控开始委托</param>
        /// <returns></returns>
        public ModelErr MonitorOpen(string ip, int dstPort, TcpipServer.DelegateMonitorStart monitorStart)
        {
            ModelErr err = new ModelErr();

            try
            {
                //实例化一个Socket对象，确定网络类型，Socket类型，协议类型
                _Socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                _Socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                IPEndPoint IEP = new IPEndPoint(IPAddress.Parse(ip), int.Parse(dstPort.ToString()));
                //绑定ip和端口
                _Socket.Bind(IEP);
                //开启监听
                _Socket.Listen(10);
                //监视开始委托
                monitorStart(DateTime.Now);
                ServerIp = ip;
                Dstport = dstPort;

                Thread thread = new Thread(new ParameterizedThreadStart(StartServer));
                thread.IsBackground = true;
                thread.Start(_Socket);
                return err;
            }
            catch (Exception ex)
            {
                err.Msg = ex.Message;
                err.isErr = true;
                return err;
            }
        }

        /// <summary>
        /// 监听关
        /// </summary>
        /// <returns></returns>
        public ModelErr MonitorClose()
        {
            ModelErr err = new ModelErr();

            try
            {
                //关闭监视线程
                IsMonitorOpen = false;

                if (_Socket == null)
                    return err = new ModelErr() { isErr = true, Msg = "socket为空返回" };

                if (!_Socket.Connected)
                    return err = new ModelErr() { isErr = true, Msg = "socket已关闭不需要再次操作" };

                _Socket.Shutdown(SocketShutdown.Both);
                _Socket.Close();
                return err;
            }
            catch (Exception ex)
            {
                err.Msg = ex.Message;
                err.isErr = true;
                return err;
            }
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="msg">信息内容</param>
        /// <param name="client">客户端</param>
        /// <param name="sendData"></param>
        /// <returns></returns>
        public ModelErr Send(string msg, string client, TcpipServer.DelegateSendData sendData)
        {
            ModelErr err = new ModelErr();

            try
            {
                //发送消息为空则返回
                if (msg.Trim() == "")
                {
                    return err = new ModelErr() { isErr = true, Msg = "发送消息不能为空" };
                }

                //如果不存在客户端KEY则返回
                if (!_socketList.ContainsKey(client))
                {
                    return err = new ModelErr() { isErr = true, Msg = "不存在此客户端" };
                }


                //获取发送数据的BYTE位集合
                byte[] bytes = Encoding.Default.GetBytes(msg);
                //发送数据
                _socketList[client].Send(bytes);

                //发送数据完成委托
                if (sendData != null) sendData(msg, client, DateTime.Now);
                return err;
            }
            catch (Exception ex)
            {
                err.Msg = ex.Message;
                err.isErr = true;
                return err;
            }

        }

        /// <summary>
        /// 开启服务连接
        /// </summary>
        /// <param name="obj"></param>
        private void StartServer(object obj)
        {
            string str;
            IsMonitorOpen = true;
            while (IsMonitorOpen)
            {
                //等待接收客户端连接 Accept方法返回一个用于和该客户端通信的Socket
                Socket recviceSocket = ((Socket)obj).Accept();
                //获取客户端ip和端口号
                str = recviceSocket.RemoteEndPoint.ToString();
                _socketList.Add(str, recviceSocket);

                if (HasClientToConnectEvent != null)
                    //刷新客户端连接事件       
                    HasClientToConnectEvent(_socketList, str, DateTime.Now);

                //Accept()执行过后 当前线程会阻塞 只有在有客户端连接时才会继续执行
                //创建新线程,监控接收新客户端的请求数据
                Thread thread = new Thread(StartReceive);
                thread.IsBackground = true;
                thread.Start(recviceSocket);
            }
        }

        /// <summary>
        /// 开始接收数据
        /// </summary>
        /// <param name="obj"></param>
        private void StartReceive(object obj)
        {
            string str;
            string ip;
            int readCount = 0;
            while (IsMonitorOpen)
            {

                byte[] buffer = new byte[ReceiveBufferSize];
                int count;
                try
                {
                    //Receive(Byte[]) 从绑定的 Socket 套接字接收数据，将数据存入接收缓冲区。
                    //该方法执行过后同Accept()方法一样  当前线程会阻塞 等到客户端下一次发来数据时继续执行
                    count = ((Socket)obj).Receive(buffer);
                    ip = ((Socket)obj).RemoteEndPoint.ToString();
                    if (count == 0)
                    {
                        _socketList.Remove(ip);

                        if (ClientToDisConnectEvent != null)
                            ClientToDisConnectEvent(_socketList, ip, DateTime.Now);
                        break;
                    }
                    else
                    {
                        str = Encoding.Default.GetString(buffer, 0, count).Replace("\r", "").Replace("\n", "");
                        readCount++;

                        if (ReceiveDataEvent != null)
                            ReceiveDataEvent(str, ip, DateTime.Now);

                    }
                }
                catch (Exception)
                {


                }
            }
        }
    }
}
