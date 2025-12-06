using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project
{
    public class ProductBase : IControlFactory
    {
        public virtual object CreateControl()
        {
            throw new NotImplementedException();
        }

        public virtual Label CreateLabel()
        {
            Label label = new Label();
            label.Font = new System.Drawing.Font("Segoe UI", 9F);
            label.Location = new System.Drawing.Point(4, 6);
            label.Name = "label1";
            label.Size = new System.Drawing.Size(119, 31);
            label.BackColor = Color.FromArgb(224, 224, 224);
            label.TabIndex = 1;
            label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            return label;
        }

        public virtual Panel CreatePanel()
        {
            Guna.UI2.WinForms.Guna2Panel panel = new Guna.UI2.WinForms.Guna2Panel();
            panel.CustomBorderColor = System.Drawing.Color.Silver;
            panel.CustomBorderThickness = new System.Windows.Forms.Padding(1);
            panel.Name = "guna2Panel2";
            panel.Size = new System.Drawing.Size(307, 44);
            panel.TabIndex = 0;

            return panel;
        }
    }
}
