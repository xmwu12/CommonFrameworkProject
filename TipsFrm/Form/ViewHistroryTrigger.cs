using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TipsFrm
{
    public partial class ViewHistroryTrigger : ViewNomalTrigger
    {
        /// <summary>
        /// 声明基类
        /// </summary>
        internal override CreateBase _createbase { get; set; }
        /// <summary>
        /// 获取历史报警
        /// </summary>
        public event DelegateGetHistoryInfos<ModelTriggerInfo> GetHistorys;

        public ViewHistroryTrigger()
        {
            InitializeComponent();
            IsHideDate = false;

            IShow<ModelTriggerInfo, DataGridView> iShow1 = new HistoryTriggerShow();//实例化显示接口
            IConfigSave<ModelTriggerInfo> iConfigSave1 = null;//实例化保存接口
            //ICurRefreshInfo<ViewNomalTrigger> iDataRefresh = new HistoryTriggerRefreshInfo();
            _createbase = new CreateTriggerByHistory<ModelTriggerInfo>(iShow1, iConfigSave1);//实例化触发显示

            _mTuples.Add(new Tuple<string, string>("系统信息", Application.StartupPath + "\\SysConfig1.con"));
            _aTuples.Add(new Tuple<string, string>("报警信息1", Application.StartupPath + "\\SysConfig4.con"));
            _useTrigger = new UserTriggerInfo(_mTuples, _aTuples,this);

            (_useTrigger as UserTriggerInfo).Refresh += new DelegateViewRefresh(()=> 
            {
                this.Invoke(new Action(() => 
                {
                    DgvRefresh();
                }));
            });
            
        }

        public ViewHistroryTrigger(IUserTriggerInfo<ModelTriggerInfo> useTrigger)
        {
            InitializeComponent();
            IsHideDate = false;

            IShow<ModelTriggerInfo, DataGridView> iShow1 = new HistoryTriggerShow();//实例化显示接口
            IConfigSave<ModelTriggerInfo> iConfigSave1 = null;//实例化保存接口
            //ICurRefreshInfo<ViewNomalTrigger> iDataRefresh = new HistoryTriggerRefreshInfo();
            _createbase = new CreateTriggerByHistory<ModelTriggerInfo>(iShow1, iConfigSave1);//实例化触发显示

            _mTuples= useTrigger.SysInfos;
            _aTuples= useTrigger.AlarmInfos;
            _useTrigger = useTrigger;

            (_useTrigger as UserTriggerInfo).Refresh += new DelegateViewRefresh(InvokeRefresh);
        }

        private void ViewHistroryTrigger_Load(object sender, EventArgs e)
        {
            
            DgvRefresh();
        }

        public override void pageSel_pageChangeEventHandler()
        {
            DgvRefresh();
        }

        #region 公共方法

        /// <summary>
        /// DGV刷新
        /// </summary>
        public override void DgvRefresh()
        {
            (_createbase as CreateTrigger<ModelTriggerInfo>).CurModels = UserTriggerInfo.CurTriggers;
            var result = (_createbase as CreateTriggerByHistory<ModelTriggerInfo>).Show("", pageSel.PageIndex, DgvShow, GetHistorys);
            pageSel.PageCount = result.GetT;
        }

        /// <summary>
        /// 筛选DGV刷新
        /// </summary>
        public override void DgvSearchRefresh()
        {
            (_createbase as CreateTrigger<ModelTriggerInfo>).CurModels = UserTriggerInfo.CurTriggers;

            var info = new Tuple<bool, bool>(InfoCb.Checked, AlarmCb.Checked);
            var fin = new Tuple<bool, bool>(NoFinCb.Checked, FinCb.Checked);
            var level = new Tuple<bool, bool, bool>(LowCb.Checked, NomalCb.Checked, HighCb.Checked);

            var Sdate = Convert.ToDateTime(string.Format("{0}/{1}/{2} 00:00:00", Stime.Value.Year, Stime.Value.Month, Stime.Value.Day));
            var Edate = Convert.ToDateTime(string.Format("{0}/{1}/{2} 23:59:59", Etime.Value.Year, Etime.Value.Month, Etime.Value.Day));

            var result = (_createbase as CreateTriggerByHistory<ModelTriggerInfo>).SeachShow(SeachTx.Text, Sdate, Edate, level, info, fin, pageSel.PageIndex, DgvShow, GetHistorys);
            pageSel.PageCount = result.GetT;
        }

        public override void ViewNomalTrigger_FormClosing(object sender, FormClosingEventArgs e)
        {
            (_useTrigger as UserTriggerInfo).Refresh -= new DelegateViewRefresh(InvokeRefresh);
        }

        public override void InvokeRefresh()
        {
            this.Invoke(new Action(() =>
            {
                DgvRefresh();
            }));
        }

        #endregion
    }
}
