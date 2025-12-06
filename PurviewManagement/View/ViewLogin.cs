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
    public partial class ViewLogin : Form
    {
        public delegate void CallBackUpdateUser();
        public event CallBackUpdateUser UpdateUser;

        public ViewLogin()
        {
            InitializeComponent();
        }

        private void controlLogin1_Load(object sender, EventArgs e)
        {
            controlLogin1.LoginBtnEventage += new ControlLogin.CallBackLogin(() =>
            {
                if (UpdateUser != null) UpdateUser();
                this.Close();
            });

            controlLogin1.CancelBtnEventage += new ControlLogin.CallBackCancel(() =>
            {
                this.Close();
            });
        }
    }
}
