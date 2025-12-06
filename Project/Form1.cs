using CommonMethod;
using PurviewManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ViewLogin = PurviewManagement.ViewLogin;

namespace Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ViewLogin view = new ViewLogin();
            view.StartPosition = FormStartPosition.CenterScreen;
            view.ShowDialog();
        }
    }
}


