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
    public partial class ViewTipsTest : Form
    {
        private IUserTriggerInfo<ModelTriggerInfo> useTrigger;
        /// <summary>
        /// 系统信息集合
        /// </summary>
        private List<Tuple<string, string>> _mTuples { get; set; } = new List<Tuple<string, string>>();
        /// <summary>
        /// 报警信息集合
        /// </summary>
        private List<Tuple<string, string>> _aTuples { get; set; } = new List<Tuple<string, string>>();

        public ViewTipsTest()
        {
            InitializeComponent();
            _mTuples.Add(new Tuple<string, string>("系统信息", Application.StartupPath + "\\SysConfig1.con"));
            _aTuples.Add(new Tuple<string, string>("报警信息1", Application.StartupPath + "\\SysConfig4.con"));
            //这边多加一组，那么生成tabPage的时候，就会多产生一个选项卡界面
            //_aTuples.Add(new Tuple<string, string>("报警信息2", Application.StartupPath + "\\SysConfig4.con"));
            useTrigger = new UserTriggerInfo(_mTuples, _aTuples, this);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            useTrigger.TriggerInfoCreate("SYS01", EmInfoType.Sys);
            useTrigger.TriggerInfoCreate("ERR01", EmInfoType.Alarm);
            useTrigger.TipsShow();
        }

        private void ViewTipsTest_Load(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            useTrigger.TriggerInfoEnd("SYS01", EmInfoType.Sys, null);
            useTrigger.TriggerInfoEnd("ERR01", EmInfoType.Alarm, null);
            useTrigger.TipsShow();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            ViewNomalTrigger viewTrigger = new ViewNomalTrigger(useTrigger);
            viewTrigger.StartPosition = FormStartPosition.CenterScreen;
            viewTrigger.Show();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            //ViewHistroryTrigger viewTrigger = new ViewHistroryTrigger(useTrigger);
            //viewTrigger.StartPosition = FormStartPosition.CenterScreen;
            //viewTrigger.Show();
        }
    }
}
