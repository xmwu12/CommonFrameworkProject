using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogCtrl.BLL.Interface
{
    /// <summary>
    /// 定义回调委托，用于获取新的日志信息
    /// 具体来说，当有新的日志消息产生时，可以通过这个委托来调用相应的处理方法来处理这些日志消息。
    /// </summary>
    /// <param name="level"></param>
    /// <param name="msg"></param>
    public delegate void CallBackGetNewLog(EmStatue level, string msg);
    public interface IHandleLog
    {
        /// <summary>
        /// 定义事件，用于获取新的日志信息
        /// 具体来说，当有新的日志消息产生时，可以通过这个事件来调用相应的处理方法。
        /// </summary>
        event CallBackGetNewLog GetNewLogEvent;

        /// <summary>
        /// 保存日志
        /// </summary>
        /// <param name="statue"></param>
        /// <param name="msg"></param>
        void Log(EmStatue statue, string msg);

        /// <summary>
        /// 关闭日志
        /// </summary>
        void Close();

        /// <summary>
        /// 获取日志记录
        /// </summary>
        /// <returns></returns>
        List<ModelLog> GetRecordText();

        /// <summary>
        /// 设置日志记录
        /// </summary>
        /// <param name="log"></param>
        void SetRecordText(List<ModelLog> log);
    }
}
