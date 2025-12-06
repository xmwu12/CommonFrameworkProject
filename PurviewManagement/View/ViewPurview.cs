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
    public partial class ViewPurview : Form
    {
        public ViewPurview()
        {
            InitializeComponent();
        }

        private void controlPr1_Load(object sender, EventArgs e)
        {
            controlPr1.EnterEventage += new ControlPr.DelegateEnter(() =>
            {
                this.Close();
            });

            controlPr1.CancelEventage += new ControlPr.DelegateCancel(() =>
            {
                this.Close();
            });
        }
    }
}
