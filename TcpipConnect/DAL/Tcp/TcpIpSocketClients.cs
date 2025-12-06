using Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public class TcpIpSocketClients : TcpIpSocketClient
    {
        /// <summary>
        /// 服务器连接状态
        /// </summary>
        public static List<ModelTcpClientStatue> ClientStatues = new List<ModelTcpClientStatue>();
        /// <summary>
        /// 线程字典
        /// </summary>
        public static Dictionary<Guid, Thread> _keyToThreads = new Dictionary<Guid, Thread>();
        /// <summary>
        /// SOCKET字典
        /// </summary>
        public static Dictionary<Guid, Socket> _keyToSockets = new Dictionary<Guid, Socket>();

        /// <summary>
        /// 服务器集合
        /// </summary>
        private static List<ModelTcpConnectServer> _severs = new List<ModelTcpConnectServer>();
        /// <summary>
        /// 是否初始化服务器
        /// </summary>
        private static bool _isInitSever = false;

        public TcpIpSocketClients()
        {
            //通常异常时间登录
            //ErrEventHandler += new TcipCilent.DelegateErr();
        }

        /// <summary>
        /// 客户端增加服务器连接
        /// </summary>
        /// <param name="modelTcps"></param>
        public void TcpipSocketClientsAdd(ModelTcpConnectServer modelTcps)
        {
            Thread td = null;
            _keyToThreads.Add(modelTcps.MainKey, td);
            Socket socket = null;
            _keyToSockets.Add(modelTcps.MainKey, socket);

            ModelTcpClientStatue modelTcpClient = new ModelTcpClientStatue();
            modelTcpClient.KeyToClient = modelTcps.MainKey;
            ClientStatues.Add(modelTcpClient);

        }

        /// <summary>
        /// 客户端减少客户端连接
        /// </summary>
        /// <param name="modelTcps"></param>
        public void TcpipSocketClientsDec(Guid key)
        {
            Thread td = _keyToThreads[key];
            Socket socket = _keyToSockets[key];


            if (td != null && socket != null)
            {
                socket.Shutdown(SocketShutdown.Both);
                socket.Close();
                td.Abort();
            }

            _keyToThreads.Remove(key);
            _keyToSockets.Remove(key);

            ModelTcpClientStatue modelTcpClient = ClientStatues.Find(s => s.KeyToClient == key);
            ClientStatues.Remove(modelTcpClient);
        }

        /// <summary>
        /// 初始化服务器
        /// </summary>
        /// <param name="tcpConnectSevers">服务器实体类集合</param>
        public void InitConnect(List<ModelTcpConnectServer> tcpConnectSevers)
        {
            _severs = tcpConnectSevers;

            for (int i = 0; i < tcpConnectSevers.Count; i++)
            {
                //检查ClientStatues列表中是否已经存在一个ModelTcpClientStatue对象，其KeyToClient属性与当前遍历的服务器的MainKey属性相等。
                //如果不存在，即对于这个服务器，客户端还没有记录其连接状态，那么继续执行下面的代码。

                if (!ClientStatues.Exists(s => s.KeyToClient == tcpConnectSevers[i].MainKey))
                {
                    //创建一个新的ModelTcpClientStatue对象，并将其KeyToClient属性设置为当前服务器的MainKey。
                    ModelTcpClientStatue tcpClientStatue = new ModelTcpClientStatue() { KeyToClient = tcpConnectSevers[i].MainKey };
                    //然后将这个新的ModelTcpClientStatue对象添加到ClientStatues列表中，以便记录这个服务器的连接状态。
                    ClientStatues.Add(tcpClientStatue);

                    //创建一个新的Thread对象，并将其初始化为null，然后将这个对象添加到_keyToThreads字典中，键为当前服务器的MainKey。
                    //创建一个新的Socket对象，并将其初始化为null，然后将这个对象添加到_keyToSockets字典中，键为当前服务器的MainKey。
                    //这两段代码的目的是为每个新的服务器连接分配一个对应的线程和Socket对象，并将它们存储在字典中以便后续操作。
                    Thread td = null;
                    _keyToThreads.Add(tcpConnectSevers[i].MainKey, td);
                    Socket socket = null;
                    _keyToSockets.Add(tcpConnectSevers[i].MainKey, socket);
                }
            }
        }

        /// <summary>
        /// 连接全部服务器,根据_keyToThreads、_keyToSockets这两个字典的键值对，连接全部服务器
        /// </summary>
        /// <param name="tcpConnectSevers"></param>
        public ModelErr ConnectAllSevers()
        {

            if (_severs == null) { return new ModelErr() { isErr = true, Msg = "请先初始化服务器" }; }

            Task.Run(() =>
            {
                for (int i = 0; i < _severs.Count; i++)
                {

                    Thread td = _keyToThreads[_severs[i].MainKey];
                    Socket socket = _keyToSockets[_severs[i].MainKey];
                    if (td == null) socket = null;
                    if ((socket == null) && _severs[i].IsConnect)
                    {
                        this.ConnectOpen(_severs[i], ClientStatues[i], ref socket, ref td);
                        _keyToThreads[_severs[i].MainKey] = td;
                        _keyToSockets[_severs[i].MainKey] = socket;
                    }

                }


            });

            return new ModelErr();
        }

        /// <summary>
        /// 连接服务器
        /// </summary>
        /// <param name="tcpConnectSevers"></param>
        public void ConnectSever(ModelTcpConnectServer tcpConnectSever)
        {
            Task.Run(() =>
            {
                Thread td = _keyToThreads[tcpConnectSever.MainKey];
                Socket socket = _keyToSockets[tcpConnectSever.MainKey];

                if ((socket == null || !socket.Connected) && tcpConnectSever.IsConnect)
                {
                    this.ConnectOpen(tcpConnectSever, ClientStatues.Find(s => s.KeyToClient == tcpConnectSever.MainKey), ref socket, ref td);
                    _keyToThreads[tcpConnectSever.MainKey] = td;
                    _keyToSockets[tcpConnectSever.MainKey] = socket;
                }
            });

        }

        #region DisConnectAllSevers关闭全部服务器有bug 方法示例
        ///// <summary>
        ///// 关闭全部服务器，根据_keyToThreads、_keyToSockets这两个字典的键值对，关闭全部服务器
        ///// </summary>
        ///// <param name="tcpConnectSevers"></param>
        //public void DisConnectAllSevers(List<ModelTcpConnectServer> tcpConnectSevers)
        //{
        //    for (int i = 0; i < tcpConnectSevers.Count; i++)
        //    {
        //        // ModelTcpConnectServer tcpConnectSever = tcpConnectSevers.Find(s => s.MainKey == ClientStatues[i].KeyToClient);



        //        Thread td = _keyToThreads[tcpConnectSevers[i].MainKey];
        //        Socket socket = _keyToSockets[tcpConnectSevers[i].MainKey];

        //        if (socket != null)
        //        {
        //            this.ConnectClose(tcpConnectSevers[i], ClientStatues[i], ref socket, ref td);
        //            _keyToThreads[tcpConnectSevers[i].MainKey] = null;
        //            _keyToSockets[tcpConnectSevers[i].MainKey] = null;
        //        }

        //    }
        //}
        #endregion

        /// <summary>
        /// 关闭全部服务器
        /// </summary>
        /// <param name="tcpConnectSevers"></param>
        public void DisConnectAllSevers()
        {
            // 使用内部的服务器列表
            for (int i = 0; i < _severs.Count; i++)
            {
                Guid mainKey = _severs[i].MainKey;

                if (_keyToSockets.TryGetValue(mainKey, out Socket socket) &&
                    _keyToThreads.TryGetValue(mainKey, out Thread thread))
                {
                    if (socket != null && i < ClientStatues.Count)
                    {
                        this.ConnectClose(_severs[i], ClientStatues[i], ref socket, ref thread);
                        _keyToThreads[mainKey] = null;
                        _keyToSockets[mainKey] = null;
                    }
                }
            }
        }

        public List<ModelTcpConnectServer> GetAllServers(string path)
        {
            IConfig<ModelConfig> config = new JsonConfig<ModelConfig>();
            var curConfig = config.ReadConfig(path);
            curConfig = curConfig == null ? new ModelConfig() : curConfig;
            return curConfig.Servers;
        }

    }
}
