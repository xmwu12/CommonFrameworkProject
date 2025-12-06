using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogCtrl
{
    /// <summary>
    /// 系统日志类型枚举
    /// </summary>
    public enum EmStatue
    {
        /// <summary>
        /// 全部不写入
        /// </summary>
        Off,
        /// <summary>
        /// 致命错误
        /// </summary>
        Fatal,
        /// <summary>
        /// 一般错误
        /// </summary>
        Error,
        /// <summary>
        /// 警告
        /// </summary>
        Warn,
        /// <summary>
        /// 信息
        /// </summary>
        Info,
        /// <summary>
        /// 调试信息
        /// </summary>
        Debug,
        /// <summary>
        /// 全部写入
        /// </summary>
        All
    }

    /// <summary>
    /// 日志类型
    /// </summary>
    public enum LogType
    {
        SysLog, TcpLog
    }
}
