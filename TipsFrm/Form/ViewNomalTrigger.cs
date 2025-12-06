using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TipsFrm.Model;

namespace TipsFrm
{
    public partial class ViewNomalTrigger : Form
    {
        #region 私有字段
        /// <summary>
        /// 系统信息集合
        /// </summary>
        internal List<Tuple<string, string>> _mTuples { get; set; } = new List<Tuple<string, string>>();
        /// <summary>
        /// 报警信息集合
        /// </summary>
        internal List<Tuple<string, string>> _aTuples { get; set; } = new List<Tuple<string, string>>();
        /// <summary>
        /// 声明用户控制接口
        /// </summary>
        internal IUserTriggerInfo<ModelTriggerInfo> _useTrigger;
        /// <summary>
        /// 是否显示工具栏
        /// </summary>
        private bool _isHideTool = false;
        /// <summary>
        /// 是否隐藏日期
        /// </summary>
        private bool _isHideDate = false;
        /// <summary>
        /// 声明基类
        /// </summary>
        internal virtual CreateBase _createbase { get; set; }
        #endregion

        #region 公共属性
        /// <summary>
        /// 隐藏工具栏
        /// </summary>
        public bool IsHideTool
        {
            get { return _isHideTool; }
            set 
            {
                _isHideTool = value;
                if(value)
                {
                    ToolPanel.Visible = false;
                }
                else
                {
                    ToolPanel.Visible = true;
                }
            }
        }
        /// <summary>
        /// 隐藏日期显示
        /// </summary>
        public bool IsHideDate
        {
            get { return _isHideDate; }
            set
            {
                _isHideDate = value;
                if (value)
                {
                    DatePanel.Visible = false;
                }
                else
                {
                    DatePanel.Visible = true;
                }
            }
        }
        #endregion

        public ViewNomalTrigger()
        {
            InitializeComponent();

            IShow<ModelTriggerInfo, DataGridView> iShow1 = new CurTriggerShow();//实例化显示接口
            IConfigSave<ModelTriggerInfo> iConfigSave1 = null;//实例化保存接口
            //ICurRefreshInfo<ViewNomalTrigger> iDataRefresh = new TriggerRefreshInfo();
            _createbase = new CreateTrigger<ModelTriggerInfo>(iShow1, iConfigSave1);//实例化触发显示

            _mTuples.Add(new Tuple<string, string>("系统信息", Application.StartupPath + "\\SysConfig1.con"));
            _aTuples.Add(new Tuple<string, string>("报警信息1", Application.StartupPath + "\\SysConfig4.con"));
            _useTrigger = new UserTriggerInfo(_mTuples, _aTuples,this);

            (_useTrigger as UserTriggerInfo).Refresh += new DelegateViewRefresh(() =>
            {
                this.Invoke(new Action(() =>
                {
                    DgvRefresh();
                }));
            });
        }

        public ViewNomalTrigger(IUserTriggerInfo<ModelTriggerInfo> useTrigger)
        {
            InitializeComponent();

            _mTuples = useTrigger.SysInfos;//系统信息集合
            _aTuples = useTrigger.AlarmInfos;///报警信息集合
            _useTrigger = useTrigger;
            IShow<ModelTriggerInfo, DataGridView> iShow1 = new CurTriggerShow();//实例化显示接口
            IConfigSave<ModelTriggerInfo> iConfigSave1 = null;//实例化保存接口
            //ICurRefreshInfo<ViewNomalTrigger> iDataRefresh = new TriggerRefreshInfo();
            _createbase = new CreateTrigger<ModelTriggerInfo>(iShow1, iConfigSave1);//实例化触发显示

            (_useTrigger as UserTriggerInfo).Refresh += new DelegateViewRefresh(InvokeRefresh);
        }

        #region 公共方法

        /// <summary>
        /// 配置画面弹出
        /// </summary>
        public void ConfigView()
        {
            ViewToConfig config = new ViewToConfig(_mTuples, _aTuples);
            config.StartPosition = FormStartPosition.CenterScreen;
            config.ShowDialog();
        }

        /// <summary>
        /// DGV刷新
        /// </summary>
        public virtual void DgvRefresh()
        {
            //将_createbase基类强转成CreateTrigger类，并且将数据层CurTriggers的数据传递给基类(显示层)CurModels
            (_createbase as CreateTrigger<ModelTriggerInfo>).CurModels = UserTriggerInfo.CurTriggers;
            //调用基类(显示层)的Show方法，显示数据，并返回页面总数量
            var result = (_createbase as CreateTrigger<ModelTriggerInfo>).Show("", pageSel.PageIndex, DgvShow);
            //将页面总数量显示在页面数量显示框控件中
            pageSel.PageCount = result.GetT;
        }

        /// <summary>
        /// 筛选DGV刷新
        /// </summary>
        public virtual void DgvSearchRefresh()
        {
            (_createbase as CreateTrigger<ModelTriggerInfo>).CurModels = UserTriggerInfo.CurTriggers;

            var info = new Tuple<bool, bool>(InfoCb.Checked,AlarmCb.Checked);
            var fin = new Tuple<bool, bool>(NoFinCb.Checked, FinCb.Checked);
            var level=new Tuple<bool,bool,bool>(LowCb.Checked, NomalCb.Checked,HighCb.Checked);

            var result = (_createbase as CreateTrigger<ModelTriggerInfo>).SeachShow(SeachTx.Text, level,info,fin, pageSel.PageIndex, DgvShow);
            pageSel.PageCount = result.GetT;
        }

        /// <summary>
        /// 测试触发画面弹出
        /// </summary>
        public void TriggerTestView()
        {
            ViewTrigger view = new ViewTrigger(_useTrigger);
            //关联委托
            view.RefreshView = new ViewTrigger.DelegateRefreshView(() =>
            {
                //实现委托方法
                 DgvRefresh();
            });
            view.StartPosition = FormStartPosition.CenterScreen;
            view.ShowDialog();
        }

        /// <summary>
        /// 多线程刷新
        /// </summary>
        public virtual void InvokeRefresh()
        {
            try
            {

                if (this.IsHandleCreated)
                {
                    this.Invoke(new Action(() =>
                    {
                        DgvRefresh();
                    }));
                }
            }
            catch
            {

            }
        }
        #endregion

        #region 控件事件
        private void Form1_Load(object sender, EventArgs e)
        {
            Stime.Value = DateTime.Now;
            Etime.Value = DateTime.Now;

            Task.Run(() => 
            {
                Thread.Sleep(400);
                
                InvokeRefresh();
            });
           
            //(_createbase as CreateTrigger<ModelTriggerInfo>).DataRefreshStart(this);
            
        }

        private void ConfigBtn_Click(object sender, EventArgs e)
        {
            ConfigView();
        }

        private void TriggerCreateBtn_Click(object sender, EventArgs e)
        {
            TriggerTestView();
        }



        public virtual void pageSel_pageChangeEventHandler()
        {
            DgvRefresh();
        }

        #endregion

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            //(_createbase as CreateTrigger<ModelTriggerInfo>).DataRefreshStart(this);
            DgvRefresh();
        }

        private void SeachBtn_Click(object sender, EventArgs e)
        {
            //(_createbase as CreateTrigger<ModelTriggerInfo>).DataRefreshEnd();
            DgvSearchRefresh();
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void InfoCb_CheckedChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// 如果当前复选框未被选中，则检查其所在容器内的所有Guna2CheckBox
        /// 最少有一个复选框被选中，如果所有复选框均未被选中，则将当前复选框设为选中状态
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CheckedChanged(object sender, EventArgs e)
        {
            Guna.UI2.WinForms.Guna2CheckBox cb = (Guna.UI2.WinForms.Guna2CheckBox)sender;//强制转换sender
            var panel = cb.Parent;//当前CB的父容器
            if (!cb.Checked)
            {
                bool isAllFalse = true;//全部false标志
                foreach (Control c in panel.Controls)
                {
                    if (c is Guna.UI2.WinForms.Guna2CheckBox)//如果控件为CB
                    {
                        Guna.UI2.WinForms.Guna2CheckBox otherCb = (Guna.UI2.WinForms.Guna2CheckBox)c;
                        if (otherCb.Checked)
                        {
                            isAllFalse = false;
                            break;
                        }
                    }
                }
                if (isAllFalse)
                {
                    cb.Checked = true;
                }
            }
        }

        public virtual  void ViewNomalTrigger_FormClosing(object sender, FormClosingEventArgs e)
        {
            (_useTrigger as UserTriggerInfo).Refresh -= new DelegateViewRefresh(InvokeRefresh);
        }

        private void pageSel_ShowSourceChanged(object currentSource)
        {

        }

        private void RstBtn_Click(object sender, EventArgs e)
        {
            (_useTrigger as UserTriggerInfo).TriggerInfoAllEnd(EmInfoType.Alarm,null);
            (_useTrigger as UserTriggerInfo).TriggerInfoAllEnd(EmInfoType.Sys, null);
        }
    }
}
