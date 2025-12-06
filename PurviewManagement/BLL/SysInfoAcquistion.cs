using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PurviewManagement
{
    /// <summary>
    /// 系统信息委托
    /// </summary>
    /// <param name="level">等级</param>
    /// <param name="msg">信息</param>
    public delegate void CallBackSysInfo(int level, string msg);

    /// <summary>
    /// 系统信息获取类
    /// </summary>
    public class SysInfoAcquistion
    {
        private static SysInfoAcquistion _instance;

        private SysInfoAcquistion()
        {
        }

        public static SysInfoAcquistion GetInstance()
        {
            if (_instance == null)
            {
                _instance = new SysInfoAcquistion();
            }
            return _instance;
        }

        private event CallBackSysInfo _sysinfo;

        /// <summary>
        /// 登录事件
        /// </summary>
        /// <param name="level"></param>
        /// <param name="msg"></param>
        public void Login(CallBackSysInfo backSysInfo)
        {
            _sysinfo += backSysInfo;
        }

        /// <summary>
        /// 注销事件
        /// </summary>
        /// <param name="backSysInfo"></param>
        public void LogOff(CallBackSysInfo backSysInfo)
        {
            _sysinfo -= backSysInfo;
        }

        /// <summary>
        /// 写系统信息(0:信息，1：异常，2：严重)
        /// </summary>
        /// <param name="level"></param>
        /// <param name="msg"></param>
        public void WriteInfo(int level, string msg)
        {
            if (_sysinfo != null)
            {
                _sysinfo(level, msg);
            }
        }
    }
}

