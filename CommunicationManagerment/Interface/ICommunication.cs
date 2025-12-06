using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.AxHost;

namespace CommunicationManagerment
{
    /// <summary>
    /// 通讯通用接口(ModbusTcp用)
    /// </summary>
    /// <typeparam name="Salve"></typeparam>
    /// <typeparam name="Val"></typeparam>
    public interface ICommunication<Salve, Val>
    {
        /// <summary>
        /// 建立连接
        /// </summary>
        /// <param name="salve"></param>
        /// <returns></returns>
        Result<Salve> Connect(Salve salve);

        /// <summary>
        /// 断开连接
        /// </summary>
        /// <param name="salve"></param>
        void Disconnect(Salve salve);

        /// <summary>
        /// 读取数据
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        Result<Val> ReadData(Val data);

        /// <summary>
        /// 写入数据
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Result WriteData(Val data);
    }

    /// <summary>
    /// 获取接收数据
    /// </summary>
    /// <param name="msg"></param>
    public delegate void GetReceiveData(SalveTcpIp salve, string msg);
    /// <summary>
    /// 断开连接
    /// </summary>
    public delegate void GetDisConnect(SalveTcpIp salve);

    /// <summary>
    /// 通讯通用接口(TCP/IP用)
    /// </summary>
    /// <typeparam name="Salve"></typeparam>
    public interface ICommunication<Salve>
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        bool IsSuccess { get; set; }

        /// <summary>
        /// 获取接受数据回调函数
        /// </summary>
        event GetReceiveData CallBackGetReceiveData;

        /// <summary>
        /// 断开连接回调
        /// </summary>
        /// 当连接被动断开时（如网络故障、对方关闭连接）触发的回调，主要用于通知和状态更新。
        GetDisConnect CallBackGetDisConnect { get; set; }

        /// <summary>
        /// // 断开重连回调  
        /// </summary>
        /// 当连接断开后，用于自动重连逻辑的回调。
        GetDisConnect DisConnectReConnect { get; set; }


        // <summary>
        /// 建立连接
        /// </summary>
        /// <param name="salve"></param>
        /// <returns></returns>
        Result<Salve> Connect(Salve salve);

        /// <summary>
        /// 断开连接
        /// </summary>
        /// <param name="salve"></param>
        Result DiConnect(Salve salve);

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Result SendData(string data);
    }
}
