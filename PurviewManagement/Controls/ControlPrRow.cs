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
    public partial class ControlPrRow : UserControl
    {
        public ControlPrRow()
        {
            InitializeComponent();
            OpenShowPwBtn.FillColor = Color.Transparent;
        }

        #region 私有字段
        /// <summary>
        /// 是否显示密码
        /// </summary>
        private bool _isShowPassword = false;
        #endregion

        #region 公共方法
        /// <summary>
        /// 根据实体类更新控件显示
        /// </summary>
        public void UpdateControl(ModelPurView model)
        {
            IsUseCb.Checked = model.IsUse;
            UserNameTx.Text = model.UserName;
            UserPasswordTx.Text = PurviewConfig.GetInstance().DecryptString(PurviewConfig.GetInstance().Key, model.UserPassword);
            PType_A_Cb.Checked = model.PType[0];
            PType_B_Cb.Checked = model.PType[1];
            PType_C_Cb.Checked = model.PType[2];
            PType_D_Cb.Checked = model.PType[3];
            PType_E_Cb.Checked = model.PType[4];
            PType_F_Cb.Checked = model.PType[5];
            PType_G_Cb.Checked = model.PType[6];
            PType_H_Cb.Checked = model.PType[7];
            PType_I_Cb.Checked = model.PType[8];
            PType_J_Cb.Checked = model.PType[9];
            PType_K_Cb.Checked = model.PType[10];
        }

        /// <summary>
        /// 根据控件显示更新实体类
        /// </summary>
        /// <returns></returns>
        public ModelPurView UpdateModel()
        {
            ModelPurView model = new ModelPurView();
            model.Handle = this.Tag.ToString();
            model.IsUse = IsUseCb.Checked;
            model.UserName = UserNameTx.Text;
            UserPasswordTx.Text = UserPasswordTx.Text == "" ? "123" : UserPasswordTx.Text;
            model.UserPassword = PurviewConfig.GetInstance().EncryptString(PurviewConfig.GetInstance().Key, UserPasswordTx.Text);
            model.PType[0] = PType_A_Cb.Checked;
            model.PType[1] = PType_B_Cb.Checked;
            model.PType[2] = PType_C_Cb.Checked;
            model.PType[3] = PType_D_Cb.Checked;
            model.PType[4] = PType_E_Cb.Checked;
            model.PType[5] = PType_F_Cb.Checked;
            model.PType[6] = PType_G_Cb.Checked;
            model.PType[7] = PType_H_Cb.Checked;
            model.PType[8] = PType_I_Cb.Checked;
            model.PType[9] = PType_J_Cb.Checked;
            model.PType[10] = PType_K_Cb.Checked;
            return model;
        }

        private void OpenShowPwBtn_Click(object sender, EventArgs e)
        {
            if (!_isShowPassword)
            {
                _isShowPassword = true;
                OpenShowPwBtn.FillColor = Color.Silver;
                UserPasswordTx.PasswordChar = default;
            }
            else
            {
                _isShowPassword = false;
                OpenShowPwBtn.FillColor = Color.Transparent;
                UserPasswordTx.PasswordChar = '*';
            }
        }
    }



    #endregion

}

