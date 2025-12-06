using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{

    //系统信息委托(0:信息，1:异常  2:严重)
    public delegate void CallBackSysInfo(int level, string msg);

    /// <summary>
    /// 系统信息获取
    /// </summary>
    public class SysInfoAcquisition
    {
        private static SysInfoAcquisition _instance;
        private event CallBackSysInfo _sysInfo;

        private SysInfoAcquisition()
        {

        }
        public static SysInfoAcquisition GetInstance()
        {
            // 如果实例不存在，创建它
            if (_instance == null)
            {
                _instance = new SysInfoAcquisition();
            }
            return _instance;
        }

        /// <summary>
        /// 登陆事件
        /// </summary>
        public void Login(CallBackSysInfo backSysInfo)
        {
            _sysInfo += backSysInfo;
        }

        /// <summary>
        /// 注销事件
        /// </summary>
        public void LogOff(CallBackSysInfo backSysInfo)
        {
            _sysInfo -= backSysInfo;
        }

        /// <summary>
        /// 写系统信息(0:信息，1:异常  2:严重)
        /// </summary>
        /// <param name="msg"></param>
        public void WriteInfo(int level, string msg)
        {
            if (_sysInfo != null)
                _sysInfo(level, msg);
        }
    }
}
