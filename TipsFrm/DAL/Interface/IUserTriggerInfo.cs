using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TipsFrm.Model;

namespace TipsFrm
{
    /// <summary>
    /// 用户触发接口
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IUserTriggerInfo<T>
    {
        /// <summary>
        /// 只读系统信息(名称,路径)   
        /// </summary>
        List<Tuple<string, string>> SysInfos { get; }
        /// <summary>
        /// 只读报警信息(名称,路径)       
        /// </summary>
        List<Tuple<string, string>> AlarmInfos { get; }
        /// <summary>
        /// 获取所有系统信息
        /// </summary>
        /// <param name="paths"></param>
        /// <returns></returns>
        ModelResult<List<ModelInfo>> GetAllSysInfo();
        /// <summary>
        /// 获取所有报警
        /// </summary>
        /// <param name="paths"></param>
        /// <returns></returns>
        ModelResult<List<AlarmInfo>> GetAllAlarmInfo();
        /// <summary>
        /// 触发信息创建
        /// </summary>
        /// <param name="models"></param>
        /// <param name="triggerInfo"></param>
        /// <returns></returns>
        ModelResult TriggerInfoCreate(string code, EmInfoType type);
        /// <summary>
        /// 触发信息结束
        /// </summary>
        /// <param name="models"></param>
        /// <param name="triggerInfo"></param>
        /// <returns></returns>
        ModelResult TriggerInfoEnd(string code, EmInfoType type, DelegateRecordToHistory<T> recordToHistory);
        /// <summary>
        /// 提示显示
        /// </summary>
        /// <returns></returns>
        ModelResult TipsShow();
        /// <summary>
        /// 获取当前触发
        /// </summary>
        /// <returns></returns>
        List<ModelTriggerInfo> GetCurAlarmTriggers();
    }
}
