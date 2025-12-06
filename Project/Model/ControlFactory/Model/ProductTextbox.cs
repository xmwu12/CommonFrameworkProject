using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    public class ProductTextbox : ProductBase
    {
        public override object CreateControl()
        {
            Guna.UI2.WinForms.Guna2TextBox textBox = new Guna.UI2.WinForms.Guna2TextBox();
            textBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            textBox.DefaultText = "";
            textBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            textBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            textBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            textBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            textBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            textBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            textBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            textBox.Location = new System.Drawing.Point(129, 6);
            textBox.Name = "guna2TextBox1";
            textBox.PasswordChar = '\0';
            textBox.PlaceholderText = "";
            textBox.SelectedText = "";
            textBox.Size = new System.Drawing.Size(171, 31);
            textBox.TabIndex = 0;

            return textBox;
        }
    }
}