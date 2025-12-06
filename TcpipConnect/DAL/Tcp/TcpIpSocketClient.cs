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
    public class TcpIpSocketClient : TcipCilent.ICommunicatTcpipCilent
    {
        private ManualResetEvent timeoutObject;

        /// <summary>
        /// 链接信息(时间，类型，服务器名称，服务器IP，信息)
        /// </summary>
        public static List<Tuple<DateTime, string, string, string, string>> MsgInfos = new List<Tuple<DateTime, string, string, string, string>>();

        public event TcipCilent.HasSeverToConnectEventHandler HasSeverToConnectEvent;
        public event TcipCilent.SeverToDisConnectEventHandler SeverToDisConnectEvent;
        public event TcipCilent.DelegateErr ErrEventHandler;

        //我已经有了ReceiveDataEvent事件了，为什么还要实例化ReceiveDataEventHandler委托
        //1、存储委托实例：你可以将某些方法绑定到这个委托变量上，然后在需要的时候将这个委托变量添加到事件中，或者直接调用它。
        //2、组合多个处理方法：你可以使用+操作符将多个方法组合到同一个委托实例上，然后将这个委托实例添加到事件中。这样，当事件触发时，所有组合的方法都会按顺序执行。
        //3、条件触发：有时你可能希望在某些条件下才触发特定的委托实例，而不直接触发事件。
        //4、解耦：有时将委托实例单独存储可以让你的代码更灵活，可以更容易地进行解耦和重用。
        #region 案例解释
        //public class MyClass
        //{
        //    public event TcipCilent.ReceiveDataEventHandler ReceiveDataEvent;

        //    public TcipCilent.ReceiveDataEventHandler ReceiveData;

        //    public void Initialize()
        //    {
        //        // 假设ReceiveDataEventHandler是一个接受数据的方法签名的委托类型
        //        ReceiveData = new TcipCilent.ReceiveDataEventHandler(OnDataReceived);

        //        // 或者组合多个方法
        //        ReceiveData += new TcipCilent.ReceiveDataEventHandler(AnotherMethod);

        //        // 将委托实例添加到事件
        //        ReceiveDataEvent += ReceiveData;
        //    }

        //    private void OnDataReceived(object sender, byte[] data)
        //    {
        //        // 处理数据
        //    }

        //    private void AnotherMethod(object sender, byte[] data)
        //    {
        //        // 其他处理逻辑
        //    }
        //}
        #endregion
        public event TcipCilent.ReceiveDataEventHandler ReceiveDataEvent;
        public TcipCilent.ReceiveDataEventHandler ReceiveData;

        //消息通知事件
        //每当类内部发生消息更新（例如连接状态变化、数据接收、数据发送等）时，
        //就会触发这个事件，从而调用所有已订阅的方法，通知它们消息已经更新。
        public delegate void DelegateHasMsgUpdate();
        public event DelegateHasMsgUpdate HasMsgUpdateEvent;

        public TcpIpSocketClient()
        {

        }

        public void ConnectClose(ModelTcpConnectServer modelTcpConnect, ModelTcpClientStatue modelTcpClient, ref Socket socket, ref Thread thread)
        {
            try
            {

                socket.Shutdown(SocketShutdown.Both);
                socket.Close();
                if (thread != null) thread.Abort();

                modelTcpClient.ConnectStatue = false;


                MsgInfos.Add(new Tuple<DateTime, string, string, string, string>(DateTime.Now, "信息", modelTcpConnect.SeverName, modelTcpConnect.Ip, "已关闭"));

                if (HasMsgUpdateEvent != null)
                    HasMsgUpdateEvent();

                if (SeverToDisConnectEvent != null)
                    SeverToDisConnectEvent(modelTcpConnect);

            }
            catch (Exception ex)
            {
                MsgInfos.Add(new Tuple<DateTime, string, string, string, string>(DateTime.Now, "信息", modelTcpConnect.SeverName, modelTcpConnect.Ip, "关闭异常|" + ex.Message));

                if (HasMsgUpdateEvent != null)
                    HasMsgUpdateEvent();
            }
        }

        public void ConnectOpen(ModelTcpConnectServer modelTcpConnect, ModelTcpClientStatue modelTcpClient, ref Socket socket, ref Thread thread)
        {
            try
            {
                //缓冲区
                byte[] buffer;

                //实例化阻塞
                timeoutObject = new ManualResetEvent(false);
                //实例化socket
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                bool isConn = false;
                var callBack = new AsyncCallback((t) =>
                {
                    try
                    {
                        var newSocket = t.AsyncState as Socket;
                        if (newSocket != null)
                        {
                            //newSocket.EndConnect(t);
                            isConn = true;
                        }
                    }
                    catch
                    {
                        isConn = false;
                    }
                    finally
                    {
                        timeoutObject.Set();
                    }
                });

                //连接服务器
                socket.BeginConnect(new IPEndPoint(IPAddress.Parse(modelTcpConnect.Ip), int.Parse(modelTcpConnect.Dst.ToString())),
                                    callBack, socket);
                //阻塞等待运行结束 超时或者获取连接
                if (!timeoutObject.WaitOne(3000, false))
                {
                    socket.Close();
                    if (!isConn)
                    {
                        throw new Exception("连接失败");
                    }

                }

                modelTcpClient.ConnectStatue = true;

                MsgInfos.Add(new Tuple<DateTime, string, string, string, string>(DateTime.Now, "信息", modelTcpConnect.SeverName, modelTcpConnect.Ip, "已连接"));

                if (HasMsgUpdateEvent != null)
                    HasMsgUpdateEvent();

                if (HasSeverToConnectEvent != null)
                    HasSeverToConnectEvent(modelTcpConnect);

                Socket readSocket = socket;

                thread = new Thread(() =>
                {
                    string str = "";
                    while (true)
                    {
                        try
                        {
                            buffer = new byte[2048];
                            int result = readSocket.Receive(buffer);
                            if (result == 0)
                            {
                                break;
                            }
                            else
                            {
                                str += Encoding.Default.GetString(buffer);

                            }

                            if (ReceiveDataEvent != null)
                            {
                                ReceiveDataEvent(modelTcpConnect, str);
                            }

                            if (ReceiveData != null)
                            {
                                ReceiveData(modelTcpConnect, str);
                            }

                            MsgInfos.Add(new Tuple<DateTime, string, string, string, string>(DateTime.Now, "接收", modelTcpConnect.SeverName, modelTcpConnect.Ip, str));

                            if (HasMsgUpdateEvent != null)
                                HasMsgUpdateEvent();

                        }
                        catch (Exception ex)
                        {
                            MsgInfos.Add(new Tuple<DateTime, string, string, string, string>(DateTime.Now, "信息", modelTcpConnect.SeverName, modelTcpConnect.Ip, "接受异常|" + ex.ToString()));
                            if (HasMsgUpdateEvent != null)
                                HasMsgUpdateEvent();

                            if (ex.ToString().Contains("远程主机强迫关闭了一个现有的连接")
                            || ex.ToString().Contains("积极拒绝"))
                            {
                                if (ErrEventHandler != null)
                                    ErrEventHandler(modelTcpConnect, modelTcpClient);
                            }
                            break;

                        }
                    }
                });
                thread.IsBackground = true;
                thread.Start();
            }
            catch (Exception ex)
            {
                MsgInfos.Add(new Tuple<DateTime, string, string, string, string>(DateTime.Now, "信息", modelTcpConnect.SeverName, modelTcpConnect.Ip, "失败|" + ex.ToString()));

                if (HasMsgUpdateEvent != null)
                    HasMsgUpdateEvent();

                if (ex.ToString().Contains("远程主机强迫关闭了一个现有的连接")
                         || ex.ToString().Contains("积极拒绝")
                         || ex.ToString().Contains("失败"))
                {
                    if (ErrEventHandler != null)
                        ErrEventHandler(modelTcpConnect, modelTcpClient);
                }
            }
        }

        public void Send(ModelTcpConnectServer modelTcpConnect, string data, Socket socket)
        {
            int a = data.Length;
            socket.Send(Encoding.Default.GetBytes(data));

            MsgInfos.Add(new Tuple<DateTime, string, string, string, string>(DateTime.Now, "发送", modelTcpConnect.SeverName, modelTcpConnect.Ip, data));

            if (HasMsgUpdateEvent != null)
                HasMsgUpdateEvent();
        }
    }
}





