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
    public partial class ViewToConfig : Form
    {
        /// <summary>
        /// 系统信息集合
        /// </summary>
        List<Tuple<string, string>> _mTuples;

        /// <summary>
        /// 报警信息集合
        /// </summary>
        List<Tuple<string, string>> _aTuples;


        public ViewToConfig(List<Tuple<string, string>> mTuples, List<Tuple<string, string>> aTuples)
        {
            InitializeComponent();
            _mTuples = mTuples;
            _aTuples = aTuples;
        }

        private void ViewToConfig_Load(object sender, EventArgs e)
        {
            IUserCreateConfigPageFunc<Guna.UI2.WinForms.Guna2TabControl> userCreateConfig = new UserCreateConfigPageFunc( _mTuples, _aTuples);
            userCreateConfig.Create(ConfinTab);
        }
    }
}
