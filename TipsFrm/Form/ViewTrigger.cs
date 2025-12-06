using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TipsFrm.Model;

namespace TipsFrm
{
    public partial class ViewTrigger : Form
    {
        //创建刷新窗体的委托
        public delegate void DelegateRefreshView();
        //实例化委托对象
        public DelegateRefreshView RefreshView;

        /// <summary>
        /// 触发模式(On/Off)
        /// </summary>
        public enum EmTriggerMode
        {
            On,
            Off
        }

        /// <summary>
        /// 触发模式
        /// </summary>
        private EmTriggerMode _emTrigger;

        /// <summary>
        /// 用户触发接口
        /// </summary>
        IUserTriggerInfo<ModelTriggerInfo> _iUserTrigger;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="iUserTrigger"></param>
        public ViewTrigger(IUserTriggerInfo<ModelTriggerInfo> iUserTrigger)
        {
            //控件初始化器
            InitializeComponent();
            //默认触发模式为强制触发
            TriggerCb.Checked = true;
            //传入触发接口
            _iUserTrigger = iUserTrigger;
        }

        private void OkBtn_Click(object sender, EventArgs e)
        {
            EmInfoType EmInfo = new EmInfoType();
            if (TypeCb.Text == "系统信息")
            {
                EmInfo = EmInfoType.Sys;
            }
            else if (TypeCb.Text == "报警信息")
            {
                EmInfo = EmInfoType.Alarm;
            }

            switch (_emTrigger)
            {
                case EmTriggerMode.On:
                    //触发报警
                    _iUserTrigger.TriggerInfoCreate(CodeTx.Text, EmInfo);
                    break;
                case EmTriggerMode.Off:
                    //解除报警
                    _iUserTrigger.TriggerInfoEnd(CodeTx.Text, EmInfo, null);
                    break;
            }

            if (RefreshView != null) RefreshView();//刷新VIEW显示
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CheckedChanged(object sender, EventArgs e)
        {
            //将sender对象强制转换为Guna2CheckBox类型
            Guna2CheckBox cb = (Guna2CheckBox)sender;
            //如果该对象被选中
            if (cb.Checked)
            {
                //遍历容器中的所有控件
                foreach (Control c in guna2Panel5.Controls)
                {
                    //如果控件和sender对象不相同且该控件为也是Guna2CheckBox类型
                    if (!c.Equals(sender) && c is Guna2CheckBox)
                    {
                        //将该控件也强转为Guna2CheckBox类型
                        Guna2CheckBox otherCb = (Guna2CheckBox)c;
                        //将其设置为未选中状态
                        otherCb.Checked = false;
                    }
                }
                if (cb.Tag.ToString() == "ON") _emTrigger = EmTriggerMode.On;
                else if (cb.Tag.ToString() == "OFF") _emTrigger = EmTriggerMode.Off;
            }
            //如果该对象未被选中
            else
            {
                //全部false标志
                bool isAllFalse = false;
                //遍历容器中的所有控件
                foreach (Control c in guna2Panel5.Controls)
                {
                    //如果该控件是Guna2CheckBox类型
                    if (c is Guna.UI2.WinForms.Guna2CheckBox)
                    {
                        //将该控件也强转为Guna2CheckBox类型
                        Guna2CheckBox otherCb = (Guna2CheckBox)c;
                        //如果该控件被选中
                        if (otherCb.Checked)
                        {
                            //容器内所有控件都未被选中
                            isAllFalse = false;
                            break;
                        }
                    }
                }
                //如果容器内所有控件都未被选中
                if (isAllFalse)
                {
                    //将该对象设置为选中状态
                    cb.Checked = true;
                }
            }
        }
    }
}

