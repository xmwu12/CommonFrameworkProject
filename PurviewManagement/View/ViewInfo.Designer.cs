namespace PurviewManagement
{
    partial class ViewInfo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.TextInfo = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.guna2Panel3.Location = new System.Drawing.Point(0, 255);
            this.guna2Panel3.Margin = new System.Windows.Forms.Padding(4);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(683, 79);
            this.guna2Panel3.TabIndex = 7;
            // 
            // TextInfo
            // 
            this.TextInfo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TextInfo.Location = new System.Drawing.Point(13, 11);
            this.TextInfo.Margin = new System.Windows.Forms.Padding(4);
            this.TextInfo.Multiline = true;
            this.TextInfo.Name = "TextInfo";
            this.TextInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TextInfo.Size = new System.Drawing.Size(653, 236);
            this.TextInfo.TabIndex = 8;
            this.TextInfo.Text = "dsadsa\r\n\r\n\r\n\r\n\r\n\r\nds\r\n\r\nds\r\n\r\nds\r\n\r\nds";
            // 
            // ViewInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(683, 334);
            this.Controls.Add(this.TextInfo);
            this.Controls.Add(this.guna2Panel3);
            this.Name = "ViewInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ViewInfo";
            this.Load += new System.EventHandler(this.ViewInfo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private System.Windows.Forms.TextBox TextInfo;
    }
}