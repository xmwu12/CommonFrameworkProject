using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    public class TcpIpClientComm : ICommunication<SalveTcpIp>
    {
        #region 实例化对象
        public bool IsSuccess { get; set; }
        public GetDisConnect CallBackGetDisConnect { get; set; }
        public GetDisConnect DisConnectReConnect { get; set; }

        public event GetReceiveData CallBackGetReceiveData;

        /// <summary>
        /// 缓冲区
        /// </summary>
        private List<byte[]> buffers = new List<byte[]>();
        /// <summary>
        /// 阻塞事件
        /// </summary>
        private ManualResetEvent timeoutObject;

        public Socket MySocket { get; set; }

        public Thread MyThread { get; set; }

        #endregion 

        public Result<SalveTcpIp> Connect(SalveTcpIp salve)
        {
            Result<SalveTcpIp> result = new Result<SalveTcpIp>();
            result.Val = salve;

            try
            {
                //缓冲区
                byte[] buffer;

                //实例化阻塞
                timeoutObject = new ManualResetEvent(false);
                //实例化socket
                MySocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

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
                MySocket.BeginConnect(new IPEndPoint(IPAddress.Parse(salve.IpAddress), int.Parse(salve.Port.ToString())),
                                    callBack, MySocket);

                //阻塞等待运行结束 超时或者获取连接
                if (!timeoutObject.WaitOne(3000, false))
                {
                    MySocket.Close();


                }

                if (!isConn)
                {
                    result.ErrorMessage = "连接失败";
                    result.Success = false;
                    return result;
                }
                else
                {
                    result.Success = true;
                    IsSuccess = true;
                }

                //Socket readSocket = socket;

                MyThread = new Thread(() =>
                {
                    string str = "";
                    while (true)
                    {
                        try
                        {
                            buffer = new byte[2048];
                            int resultLength = MySocket.Receive(buffer);
                            if (resultLength == 0)
                            {
                                IsSuccess = false;
                                salve.ConnectStatus = 0;
                                if (CallBackGetDisConnect != null) CallBackGetDisConnect(salve);
                                break;
                            }
                            else
                            {
                                str += Encoding.Default.GetString(buffer);

                            }




                        }
                        catch (Exception ex)
                        {
                            IsSuccess = false;
                            salve.ConnectStatus = 0;
                            if (CallBackGetDisConnect != null) CallBackGetDisConnect(salve);
                            if (ex.ToString().Contains("远程主机强迫关闭了一个现有的连接")
                            || ex.ToString().Contains("积极拒绝"))
                            {
                                if (DisConnectReConnect != null) DisConnectReConnect(salve);
                            }


                            break;

                        }
                        if (CallBackGetReceiveData != null)
                        {
                            CallBackGetReceiveData(salve, str.Replace("\0", ""));
                        }
                        str = "";
                    }
                });
                MyThread.IsBackground = true;
                MyThread.Start();


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
                IsSuccess = false;
                salve.ConnectStatus = 0;
                if (CallBackGetDisConnect != null) CallBackGetDisConnect(salve);

                if (ex.ToString().Contains("远程主机强迫关闭了一个现有的连接")
                         || ex.ToString().Contains("积极拒绝")
                         || ex.ToString().Contains("失败"))
                {
                    if (DisConnectReConnect != null) DisConnectReConnect(salve);
                }
            }

            return result;
        }

        public Result DiConnect(SalveTcpIp salve)
        {
            Result result = new Result();

            try
            {

                MySocket.Shutdown(SocketShutdown.Both);
                MySocket.Close();
                if (MyThread != null) MyThread.Abort();
                result.Success = true;
                IsSuccess = false;
                salve.ConnectStatus = 0;
                if (CallBackGetDisConnect != null) CallBackGetDisConnect(salve);

            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
                result.Success = false;
            }

            return result;
        }

        public Result SendData(string data)
        {
            Result result = new Result();

            try
            {
                int a = data.Length;
                MySocket.Send(Encoding.Default.GetBytes(data));
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }
    }
}
