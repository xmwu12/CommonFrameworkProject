using LogCtrl.BLL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;
using log4net.Config;
using System.IO;
using System.Reflection;

namespace LogCtrl.BLL.Implementations
{
    public class Log4NetHandleLog : IHandleLog
    {
        #region 私有字段

        /// <summary>
        /// 配置文件
        /// </summary>
        private string _configFile;

        /// <summary>
        /// 日志文件路径
        /// </summary>
        private string _path;

        /// <summary>
        /// 日志模型集合
        /// </summary>
        private List<ModelLog> _modelLogs = new List<ModelLog>();

        /// <summary>
        /// 锁
        /// </summary>
        private static object _lock = new object();

        #endregion

        #region 公共字段

        #endregion

        #region 公共事件

        public event CallBackGetNewLog GetNewLogEvent;

        #endregion

        #region 构造函数

        public Log4NetHandleLog(string configFile, string path)
        {
            _configFile = configFile;
            _path = path;
        }

        #endregion

        #region 公共方法

        public void Close()
        {
            throw new NotImplementedException();
        }

        public List<ModelLog> GetRecordText()
        {
            return _modelLogs;
        }

        public void Log(EmStatue statue, string msg)
        {
            lock (_lock)
            {
                log4net.GlobalContext.Properties["LogFilePath"] = _path;//设置日志文件路径
                log4net.Config.XmlConfigurator.Configure(new FileInfo(_configFile));//加载配置文件

                Type type = MethodBase.GetCurrentMethod().DeclaringType;     //这段代码可以替换成 Type type1 = typeof(Log4NetLogSave);                                                                   
                ILog m_log = LogManager.GetLogger(type);
                string m = "";

                _modelLogs.Add(new ModelLog()
                {
                    Time = DateTime.Now,
                    Statue = EmStatue.Debug,
                    Msg = msg
                });

                //这段代码的主要功能是对日志记录进行自动清理，以限制保存在内存中的日志数量。具体来说，它确保_modelLogs列表中的日志记录不超过50个。
                //如果记录超过50个，它会从列表的开头（即最早的记录）开始删除，直到列表中的记录数量减少到50个为止。这样的机制有助于避免内存使用过度增长，特别是在长时间运行的应用程序中。
                for (int i = 0; i < _modelLogs.Count - 50; i++)
                {
                    _modelLogs.RemoveAt(0);
                }

                switch (statue)
                {
                    case EmStatue.Debug:
                        m_log.Debug(msg);
                        if (GetNewLogEvent != null) GetNewLogEvent(EmStatue.Debug, msg); //更新事件
                        break;
                    case EmStatue.Info:
                        m_log.Info(msg);
                        if (GetNewLogEvent != null) GetNewLogEvent(EmStatue.Info, msg); //更新事件
                        break;
                    case EmStatue.Warn:
                        m_log.Warn(msg);
                        if (GetNewLogEvent != null) GetNewLogEvent(EmStatue.Warn, msg); //更新事件
                        break;
                    case EmStatue.Error:
                        m_log.Error(msg);
                        if (GetNewLogEvent != null) GetNewLogEvent(EmStatue.Error, msg); //更新事件
                        break;
                    case EmStatue.Fatal:
                        m_log.Fatal(msg);
                        if (GetNewLogEvent != null) GetNewLogEvent(EmStatue.Fatal, m); //更新事件
                        break;
                }
            }
        }

        public void SetRecordText(List<ModelLog> log)
        {
            _modelLogs = log;
        }

        #endregion
    }
}
