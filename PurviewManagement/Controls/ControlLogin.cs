using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static PurviewManagement.ViewInfo;

namespace PurviewManagement
{
    public partial class ControlLogin : UserControl
    {
        public ControlLogin()
        {
            InitializeComponent();

            var names = PurviewLogin.GetUser();
            if (names != null && names.Count > 0)
            {
                UserNameCombox.DataSource = names;
                UserNameCombox.SelectedIndex = 0;
            }
        }

        #region 私有字段
        /// <summary>
        /// 是否显示密码
        /// </summary>
        private bool isShowPassWord = false;
        #endregion

        #region 公共委托
        public delegate void CallBackLogin();
        public delegate void CallBackLogOff();
        public delegate void CallBackCancel();
        #endregion

        #region 公共事件
        public event CallBackLogin LoginBtnEventage;
        public event CallBackLogOff LogoffEventage;
        public event CallBackCancel CancelBtnEventage;
        #endregion

        private void OpenShowPwBtn_Click(object sender, EventArgs e)
        {
            if (!isShowPassWord)
            {
                isShowPassWord = true;
                PasswordTx.PasswordChar = default;
            }
            else
            {
                isShowPassWord = false;
                PasswordTx.PasswordChar = '*';
            }
        }

        /// <summary>
        /// 登录按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LoginBtn_Click(object sender, EventArgs e)
        {
            if (UserNameCombox.SelectedIndex < 0) //如果没有选择任何项，SelectedIndex的值通常会被设置为-1。这意味着选择了列表中的第一个项的索引是0，第二个是1，依此类推，而-1表示没有选择任何项。
            {
                IShowInfo info = new ShowInfo();
                info.ShowMsg("当前用户名称为空...");
                SysInfoAcquistion.GetInstance().WriteInfo(0, "当前用户名称为空...");
                return;
            }
            if (PasswordTx.Text.Trim() == "")
            {
                IShowInfo info = new ShowInfo();
                info.ShowMsg("当前密码不能为空...");
                SysInfoAcquistion.GetInstance().WriteInfo(0, "当前密码不能为空...");
                return;
            }
            var statue = PurviewLogin.Login(UserNameCombox.SelectedItem.ToString(), PasswordTx.Text.Trim());
            if (!statue)
            {
                IShowInfo info = new ShowInfo();
                info.ShowMsg("用户或者密码不匹配...");
                SysInfoAcquistion.GetInstance().WriteInfo(0, "用户或者密码不匹配...");
                return;
            }
            else
            {
                SysInfoAcquistion.GetInstance().WriteInfo(1, "用户登录成功...");
            }

            //这行代码用于检查LoginBtnEventage事件是否有任何订阅者。在C#中，事件默认值是null，因此在触发事件之前，
            //通常需要检查事件是否为null，以防止在没有订阅者的情况下调用事件时引发NullReferenceException。
            if (LoginBtnEventage != null)
            {
                //如果LoginBtnEventage事件不为null（即有订阅者），则调用该事件。在C#中，事件的调用实际上就是调用所有订阅该事件的方法（即事件的处理程序）。
                //这里调用LoginBtnEventage事件意味着调用所有订阅此事件的方法，
                //这些方法通常用于在登录按钮被点击后执行某些特定的操作，比如更新UI状态、记录日志或者进行其他业务逻辑处理。
                LoginBtnEventage();
            }


        }

        /// <summary>
        /// 取消按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CancelBtn_Click(object sender, EventArgs e)
        {
            if (CancelBtnEventage != null)
            {
                CancelBtnEventage();
            }
        }

        /// <summary>
        /// 注销按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Logoff_Click(object sender, EventArgs e)
        {
            PurviewLogin.LoginOff();
            if (LogoffEventage != null)
            {
                LogoffEventage();
            }
        }
    }
}
