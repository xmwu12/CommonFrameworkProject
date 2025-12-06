using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using TipsFrm.Model;
using System.Windows.Forms;

namespace TipsFrm
{
    /// <summary>
    /// 记录数据到数据库
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="triggerInfo"></param>
    public delegate void DelegateRecordToHistory<T>(T triggerInfo);
    /// <summary>
    /// 刷新窗体
    /// </summary>
    public delegate void DelegateViewRefresh();

    /// <summary>
    /// 数据层，静态全局数据源
    /// 由业务逻辑层维护（TriggerInfoCreate、TriggerInfoEnd 等）
    /// 存储所有触发信息
    /// </summary>
    public class UserTriggerInfo : IUserTriggerInfo<ModelTriggerInfo>
    {
        /// <summary>
        /// 刷新窗体事件
        /// </summary>
        public event DelegateViewRefresh Refresh;

        /// <summary>
        /// 数据层当前触发集合
        /// </summary>
        public static List<ModelTriggerInfo> CurTriggers = new List<ModelTriggerInfo>();

        /// <summary>
        /// 弹出窗体
        /// </summary>
        public static ViewNomalTrigger viewNomal;

        /// <summary>
        /// 新增锁
        /// </summary>
        public static object Lock = new object();

        /// <summary>
        /// 用于存储和操作某个具体的服务器端控件实例
        /// </summary>
        private System.Windows.Forms.Control _c;
        /// <summary>
        /// 只读系统信息(名称,路径)   
        /// </summary>
        private List<Tuple<string, string>> _sysInfos;
        public List<Tuple<string, string>> SysInfos { get { return _sysInfos; } }

        /// <summary>
        /// 只读报警信息(名称,路径)       
        /// </summary>
        private List<Tuple<string, string>> _alarmInfos;
        public List<Tuple<string, string>> AlarmInfos { get { return _alarmInfos; } }

        /// <summary>
        /// 用户触发信息初始化器
        /// </summary>
        /// <param name="sysInfos">系统信息集合</param>
        /// <param name="alarmInfos">故障信息集合</param>
        /// <param name="c">控件对象</param>
        public UserTriggerInfo(List<Tuple<string, string>> sysInfos,
                               List<Tuple<string, string>> alarmInfos,
                               System.Windows.Forms.Control c)
        {
            _sysInfos = sysInfos;
            _alarmInfos = alarmInfos;
            _c = c;
        }


        public ModelResult<List<AlarmInfo>> GetAllAlarmInfo()
        {
            IConfigRead<AlarmInfo> readConfig = new AlarmInfoRead();
            return GetSomethingAll<AlarmInfo>(readConfig, _alarmInfos);
        }

        public ModelResult<List<ModelInfo>> GetAllSysInfo()
        {
            IConfigRead<ModelInfo> readConfig = new SysInfoRead();
            return GetSomethingAll<ModelInfo>(readConfig, _sysInfos);
        }

        public List<ModelTriggerInfo> GetCurAlarmTriggers()
        {
            //返回当前报警集合中，触发信息类型为报警，且报警未结束的集合
            return CurTriggers.FindAll(s => s.InfoType == EmInfoType.Alarm && !s.IsFin);
        }

        public ModelResult TipsShow()
        {
            _c.BeginInvoke(new Action(() =>
            {
                if (viewNomal == null || !viewNomal.Visible)
                {
                    //实例化窗体
                    viewNomal = new ViewNomalTrigger(this);
                    viewNomal.IsHideTool = true;
                    viewNomal.StartPosition = FormStartPosition.CenterScreen;
                    viewNomal.Text = "实时报警";
                    viewNomal.Show();
                }
                viewNomal.DgvRefresh();
            }));
            return new ModelResult() { isErr = false, isFin = true };
        }

        public ModelResult TriggerInfoCreate(string code, EmInfoType type)
        {
            var sysResult = GetAllSysInfo();//获取所有系统信息
            var alarmResult = GetAllAlarmInfo();//获取所有报警信息
            var sysModel = new ModelInfo();
            var alarmModel = new AlarmInfo();
            switch (type)
            {
                case EmInfoType.Sys:
                    sysModel = sysResult.GetT.Find(s => s.Code == code);
                    if (sysModel == null) return new ModelResult() { isErr = true, isFin = true, ErrMsg = "系统信息不存在该代码" };
                    var index1 = CurTriggers.FindIndex(s => s.Code == code && s.IsFin == false);
                    if (index1 < 0)
                    {
                        lock (Lock)
                        {
                            CurTriggers.Add(new ModelTriggerInfo()
                            {
                                Code = sysModel.Code,
                                InfoType = EmInfoType.Sys,
                                Level = EmLevel.None,
                                Text = sysModel.Text,
                                CreateTime = DateTime.Now,
                                IsFin = false
                            });
                        }
                    }
                    else
                    {
                        CurTriggers[index1].CreateTime = DateTime.Now;
                    }
                    break;
                case EmInfoType.Alarm:
                    alarmModel = alarmResult.GetT.Find(s => s.Code == code);
                    if (alarmModel == null) return new ModelResult() { isErr = true, isFin = true, ErrMsg = "报警信息不存在该代码" };
                    var index2 = CurTriggers.FindIndex(s => s.Code == code && s.IsFin == false);
                    if (index2 < 0)
                    {
                        lock (Lock)
                        {
                            CurTriggers.Add(new ModelTriggerInfo()
                            {
                                Code = alarmModel.Code,
                                InfoType = EmInfoType.Alarm,
                                Level = alarmModel.Level,
                                Text = alarmModel.Text,
                                CreateTime = DateTime.Now,
                                IsFin = false
                            });
                        }
                    }
                    else
                    {
                        CurTriggers[index2].CreateTime = DateTime.Now;
                    }
                    break;
            }
            if (Refresh != null) Refresh();
            return new ModelResult() { isErr = false, isFin = true };

        }

        public ModelResult TriggerInfoEnd(string code, EmInfoType type, DelegateRecordToHistory<ModelTriggerInfo> recordToHistory)
        {
            var sysResult = GetAllSysInfo();//获取所有系统信息
            var alarmResult = GetAllAlarmInfo();//获取所有报警信息
            var sysModel = new ModelInfo();
            var alarmModel = new AlarmInfo();
            switch (type)
            {
                case EmInfoType.Sys:
                    sysModel = sysResult.GetT.Find(s => s.Code == code);
                    var index1 = CurTriggers.FindIndex(s => s.Code == code && s.IsFin == false);
                    if (index1 >= 0)
                    {
                        CurTriggers[index1].EndTime = DateTime.Now;
                        CurTriggers[index1].IsFin = true;
                    }

                    if (recordToHistory != null) recordToHistory(CurTriggers[index1]);//记录到历史报警

                    break;
                case EmInfoType.Alarm:
                    alarmModel = alarmResult.GetT.Find(s => s.Code == code);
                    var index2 = CurTriggers.FindIndex(s => s.Code == code && s.IsFin == false);
                    if (index2 >= 0)
                    {
                        CurTriggers[index2].EndTime = DateTime.Now;
                        CurTriggers[index2].IsFin = true;
                    }

                    if (recordToHistory != null) recordToHistory(CurTriggers[index2]);//记录到历史报警
                    break;
            }

            if (Refresh != null) Refresh();

            return new ModelResult() { isErr = false, isFin = true };
        }

        public ModelResult TriggerInfoAllEnd(EmInfoType type, Action<List<ModelTriggerInfo>> action)
        {
            List<ModelTriggerInfo> rVals = new List<ModelTriggerInfo>();

            switch (type)
            {
                case EmInfoType.Sys:
                    for (int i = 0; i < CurTriggers.Count; i++)
                    {
                        if (!CurTriggers[i].IsFin)
                        {
                            CurTriggers[i].EndTime = DateTime.Now;
                            CurTriggers[i].IsFin = true;
                            rVals.Add(CurTriggers[i]);
                        }
                    }
                    if (action != null) action(rVals);
                    break;
                case EmInfoType.Alarm:
                    for (int i = 0; i < CurTriggers.Count; i++)
                    {
                        if (!CurTriggers[i].IsFin)
                        {
                            CurTriggers[i].EndTime = DateTime.Now;
                            CurTriggers[i].IsFin = true;
                            rVals.Add(CurTriggers[i]);
                        }
                    }
                    if (action != null) action(rVals);
                    break;
            }

            if (Refresh != null) Refresh();

            return new ModelResult() { isErr = false, isFin = true };
        }

        /// <summary>
        /// 获取所有集合
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="readConfig">读取配置</param>
        /// <param name="paths">路径集合</param>
        /// <returns></returns>
        private ModelResult<List<T>> GetSomethingAll<T>(IConfigRead<T> readConfig, List<Tuple<string, string>> paths) where T : ModelInfo
        {
            List<T> models = new List<T>();
            for (int i = 0; i < paths.Count; i++)
            {
                DelegateReadFunc<T> delegateRead = new DelegateReadFunc<T>(() =>
                {
                    //实例化配置读取类
                    IUserConfigFunc<T> userFunc = new UserConfigFunc<T>();
                    var result = userFunc.ReadInfoConfigByJson(paths[i].Item2);
                    return result.GetTs;
                });
                var curResult = readConfig.Read(delegateRead);
                if (!curResult.isErr)
                {
                    curResult.GetTs = curResult.GetTs == null ? new List<T>() : curResult.GetTs;
                    models.AddRange(curResult.GetTs);
                }
            }
            return new ModelResult<List<T>>() { isErr = false, isFin = true, GetT = models };
        }
    }
}
