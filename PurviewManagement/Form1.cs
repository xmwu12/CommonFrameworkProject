using CommonMethod;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static PurviewManagement.ViewInfo;

namespace PurviewManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            PurViewPathSet.Set(Application.StartupPath + "\\PuviewConfig.JSON");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ViewLogin login = new ViewLogin();
            login.UpdateUser += new ViewLogin.CallBackUpdateUser(() =>
            {
                UserNameLb.Text = PurviewLogin.GetCurUserName();
            });
            login.StartPosition = FormStartPosition.CenterScreen;
            login.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            PurviewLogin.LoginOff();
            UserNameLb.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ViewPurview view = new ViewPurview();
            view.StartPosition = FormStartPosition.CenterScreen;
            view.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!PurViewHandle.GetInstance().Set(EmPurLevel.H))
            {
                IShowInfo info = new ShowInfo();
                info.ShowMsg("权限不足...");
                SysInfoAcquistion.GetInstance().WriteInfo(0, "权限不足...");
            }
            else
            {
                IShowInfo info = new ShowInfo();
                info.ShowMsg("权限通过...");
                SysInfoAcquistion.GetInstance().WriteInfo(0, "权限通过...");
            }
        }
    }
}
