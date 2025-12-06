using Model;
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
    public partial class ConfigCotrol : UserControl
    {
        /// <summary>
        /// 显示模式
        /// </summary>
        public enum EmShowMode
        {
            SysInfo,
            AlarmInfo
        }

        private CreateBase _createBase;
        private EmShowMode _emShowMode;
        private EmLevel _emLevel;

        #region 初始化器

        public ConfigCotrol(EmShowMode emShowMode)
        {
            InitializeComponent();
            _emShowMode = emShowMode;
            switch (emShowMode)
            {
                case EmShowMode.SysInfo:
                    IShow<ModelInfo, DataGridView> iShow1 = new SysInfoShow();
                    IConfigRead<ModelInfo> iConfigRead1 = new SysInfoRead();
                    IConfigSave<ModelInfo> iConfigSave1 = new SysInfoSave();
                    //一定要实例化对应的CreateBase子类，否则后面用对象去实现的时候会报错(null对象)
                    _createBase = new CreateInfo<ModelInfo>(iShow1, iConfigRead1, iConfigSave1);
                    LevelPanel.Visible = false;//隐藏报警等级筛选容器
                    break; ;
                case EmShowMode.AlarmInfo:
                    IShow<AlarmInfo, DataGridView> iShow2 = new AlarmInfoShow();
                    IConfigRead<AlarmInfo> iConfigRead2 = new AlarmInfoRead();
                    IConfigSave<AlarmInfo> iConfigSave2 = new AlarmInfoSave();
                    //一定要实例化对应的CreateBase子类，否则后面用对象去实现的时候会报错(null对象)
                    _createBase = new CreateAlarmInfo(iShow2, iConfigRead2, iConfigSave2);
                    break;
            }
        }

        #endregion

        #region 通用方法

        /// <summary>
        /// DGV刷新
        /// </summary>
        private void DgvRefresh()
        {
            switch (_emShowMode)
            {
                case EmShowMode.SysInfo:
                    var result1 = (_createBase as CreateInfo<ModelInfo>).Show("", pageSel.PageIndex, DgvShow);
                    pageSel.PageCount = result1.GetT;
                    break;
                case EmShowMode.AlarmInfo:
                    var result2 = (_createBase as CreateInfo<AlarmInfo>).Show("", pageSel.PageIndex, DgvShow);
                    pageSel.PageCount = result2.GetT;
                    break;
            }
        }

        /// <summary>
        /// 初始化配置数据
        /// </summary>
        private void InitConfigData()
        {
            var path = UserCreateConfigPageFunc.TabKeyValues[(TabPage)this.Parent];//获取当前tab的保存路径
            var result = new ModelResult();
            var resultPage = new ModelResult<int>();
            switch (_emShowMode)
            {
                case EmShowMode.SysInfo:
                    result = (_createBase as CreateInfo<ModelInfo>).ReadConfigByJson(path);
                    break;
                case EmShowMode.AlarmInfo:
                    result = (_createBase as CreateAlarmInfo).ReadConfigByJson(path);
                    break;
            }
            DgvRefresh();
            if (result.isErr) MessageBox.Show(result.ErrMsg);
        }

        /// <summary>
        /// 控件加载事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ConfigCotrol_Load(object sender, EventArgs e)
        {
            InitConfigData();
        }

        /// <summary>
        /// 界面筛选控件切换事件
        /// </summary>
        private void pageSel_pageChangeEventHandler()
        {
            DgvRefresh();
        }

        #endregion

        #region 按钮触发事件

        /// <summary>
        /// 选择框改变事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CheckedChanged(object sender, EventArgs e)
        {
            //这段代码的作用是从事件发送者中提取Guna2CheckBox对象，并基于该对象的状态进行进一步的操作，如更新警报级别和管理复选框的选中状态。
            //这种类型转换是事件处理程序中常见的操作，用于将通用的sender对象转换为具体的控件类型，以便实现特定的逻辑处理。
            Guna.UI2.WinForms.Guna2CheckBox checkBox = (Guna.UI2.WinForms.Guna2CheckBox)sender;
            if (checkBox.Checked)
            {
                switch (checkBox.TabIndex)
                {
                    case 0: _emLevel = EmLevel.Low; break;
                    case 1: _emLevel = EmLevel.Normal; break;
                    case 2: _emLevel = EmLevel.High; break;
                    default: _emLevel = EmLevel.None; break;
                }
                foreach (var c in LevelPanel.Controls)
                {
                    if (c is Guna.UI2.WinForms.Guna2CheckBox)
                    {
                        //将找到的Guna2CheckBox的C对象强制转换成Guna2CheckBox
                        var curCB = (Guna.UI2.WinForms.Guna2CheckBox)c;
                        //判断如果curCB的选中状态不等于checkBox的选中状态
                        if (!curCB.Equals(checkBox))
                            //则将curCB的选中状态设置为false
                            curCB.Checked = false;
                    }
                }
            }
            else
            {
                bool isAllFalse = false;
                foreach (var c in LevelPanel.Controls)
                {
                    if (c is Guna.UI2.WinForms.Guna2CheckBox)
                    {
                        var curCb = (Guna.UI2.WinForms.Guna2CheckBox)c;
                        if (curCb.Checked) isAllFalse = false;
                    }
                }
                if (isAllFalse)
                {
                    _emLevel = EmLevel.None;
                }
            }
        }

        /// <summary>
        /// 导入按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void IntputBtn_Click(object sender, EventArgs e)
        {
            switch (_emShowMode)
            {
                case EmShowMode.SysInfo:
                    (_createBase as CreateInfo<ModelInfo>).ReadConfigByCsv();
                    break;
                case EmShowMode.AlarmInfo:
                    (_createBase as CreateInfo<AlarmInfo>).ReadConfigByCsv();
                    break;
            }
        }

        /// <summary>
        /// 导出按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OutputBtn_Click(object sender, EventArgs e)
        {
            switch (_emShowMode)
            {
                case EmShowMode.SysInfo:
                    (_createBase as CreateInfo<ModelInfo>).SaveConfigByCsv();
                    break;
                case EmShowMode.AlarmInfo:
                    (_createBase as CreateInfo<AlarmInfo>).SaveConfigByCsv();
                    break;
            }
        }

        /// <summary>
        /// 刷新按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            DgvRefresh();
        }

        /// <summary>
        /// 保存按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SaveBtn_Click(object sender, EventArgs e)
        {
            var path = UserCreateConfigPageFunc.TabKeyValues[(TabPage)this.Parent];//获取当前tab的保存路径
            var result = new ModelResult();
            switch (_emShowMode)
            {
                case EmShowMode.SysInfo:
                    result = (_createBase as CreateInfo<ModelInfo>).SaveConfigByJson(path);
                    break;
                case EmShowMode.AlarmInfo:
                    result = (_createBase as CreateAlarmInfo).SaveConfigByJson(path);
                    break;
            }
            if (result.isErr) MessageBox.Show(result.ErrMsg);
            else MessageBox.Show("保存成功");
        }

        /// <summary>
        /// 查询按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SeachBtn_Click(object sender, EventArgs e)
        {
            switch (_emShowMode)
            {
                case EmShowMode.SysInfo:
                    var result1 = (_createBase as CreateInfo<ModelInfo>).Show(SeachTx.Text, pageSel.PageIndex, DgvShow);
                    pageSel.PageCount = result1.GetT;
                    break;
                case EmShowMode.AlarmInfo:
                    var result2 = (_createBase as CreateAlarmInfo).ShowSeach(SeachTx.Text, _emLevel, pageSel.PageIndex, DgvShow);
                    pageSel.PageCount = result2.GetT;
                    break;
            }
        }

        #endregion


    }
}


