using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    public class ProductCheckBox : ProductBase
    {
        public override object CreateControl()
        {
            Guna.UI2.WinForms.Guna2CheckBox checkBox = new Guna.UI2.WinForms.Guna2CheckBox();
            checkBox.AutoSize = true;
            checkBox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            checkBox.CheckedState.BorderRadius = 0;
            checkBox.CheckedState.BorderThickness = 0;
            checkBox.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            checkBox.Location = new System.Drawing.Point(17, 13);
            checkBox.Name = "guna2CheckBox1";
            checkBox.Size = new System.Drawing.Size(108, 16);
            checkBox.TabIndex = 0;
            checkBox.Text = "guna2CheckBox1";
            checkBox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            checkBox.UncheckedState.BorderRadius = 0;
            checkBox.UncheckedState.BorderThickness = 0;
            checkBox.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            checkBox.Font = new Font("Segoe UI", 10f);

            return checkBox;
        }
    }
}
