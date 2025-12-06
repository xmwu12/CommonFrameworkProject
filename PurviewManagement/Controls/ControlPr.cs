using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PurviewManagement
{
    public partial class ControlPr : UserControl
    {
        public ControlPr()
        {
            InitializeComponent();
        }

        #region 私有字段
        /// <summary>
        /// 是否显示密码
        /// </summary>
        private bool _isShowPassword = false;
        #endregion 

        #region 公共委托
        public delegate void DelegateEnter();
        public delegate void DelegateCancel();
        #endregion

        #region 公共事件
        public event DelegateEnter EnterEventage;
        public event DelegateCancel CancelEventage;
        #endregion

        #region 公共方法

        /// <summary>
        /// 更新所有的ControlPrRow显示
        /// </summary>
        public void UpdateAll()
        {
            if (ModelPath.GetInstance().PurViewConfigPath == "") return;
            var models = PurviewConfig.GetInstance().Read(ModelPath.GetInstance().PurViewConfigPath);
            if (models == null) return;
            for (int i = 0; i < 12; i++)
            {
                foreach (var c in this.Controls)           
                {
                    if (c is ControlPrRow && ((ControlPrRow)c).Tag.ToString() == models[i].Handle)
                    {
                        ((ControlPrRow)c).UpdateControl(models[i]);
                        break;
                    }
                    if (models[i].Handle == "admin")
                    {
                        AdminPasswordTx.Text = PurviewConfig.GetInstance().DecryptString(PurviewConfig.GetInstance().Key, models[i].UserPassword);
                    }
                }
            }
        }


        #endregion

        private void OpenShowPwBtn_Click(object sender, EventArgs e)
        {
            if (!_isShowPassword)
            {
                _isShowPassword = true;
                OpenShowPwBtn.BackColor = Color.Silver;
                AdminPasswordTx.PasswordChar = default;
            }
            else
            {
                _isShowPassword = false;
                OpenShowPwBtn.BackColor = Color.Transparent;
                AdminPasswordTx.PasswordChar = '*';
            }
        }

        private void EnterBtn_Click(object sender, EventArgs e)
        {
            List<ModelPurView> purview = new List<ModelPurView>();

            foreach (var c in this.Controls)
            {
                if (c is ControlPrRow)
                {
                    purview.Add(((ControlPrRow)c).UpdateModel());
                }
            }

            AdminPasswordTx.Text = AdminPasswordTx.Text == "" ? "123" : AdminPasswordTx.Text;

            purview.Add(new ModelPurView()
            {
                Handle = "admin",
                IsUse = true,
                UserName = AdminNameTx.Text,
                UserPassword = PurviewConfig.GetInstance().EncryptString(PurviewConfig.GetInstance().Key, AdminPasswordTx.Text),
                PType = new bool[] { false, false, false, false, false, false, false, false, false, false, true }
            });

            PurviewConfig.GetInstance().Save(purview, ModelPath.GetInstance().PurViewConfigPath);

            if (EnterEventage != null) EnterEventage();

        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            if (CancelEventage != null) CancelEventage();
        }

        private void ControlPr_Load(object sender, EventArgs e)
        {
            UpdateAll();
        }
    }
}
