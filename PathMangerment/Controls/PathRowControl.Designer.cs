namespace PathMangerment
{
    partial class PathRowControl
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PathRowControl));
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel4 = new Guna.UI2.WinForms.Guna2Panel();
            this.PathTx = new Guna.UI2.WinForms.Guna2TextBox();
            this.TitleLb = new System.Windows.Forms.Label();
            this.FileOpenBtn = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            this.guna2Panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.guna2Panel4);
            this.guna2Panel1.Controls.Add(this.guna2Panel3);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(769, 48);
            this.guna2Panel1.TabIndex = 0;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.Controls.Add(this.FileOpenBtn);
            this.guna2Panel2.CustomBorderColor = System.Drawing.Color.Silver;
            this.guna2Panel2.CustomBorderThickness = new System.Windows.Forms.Padding(0, 0, 1, 1);
            this.guna2Panel2.Location = new System.Drawing.Point(769, 0);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(63, 48);
            this.guna2Panel2.TabIndex = 0;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.guna2Panel3.Controls.Add(this.TitleLb);
            this.guna2Panel3.CustomBorderColor = System.Drawing.Color.Silver;
            this.guna2Panel3.CustomBorderThickness = new System.Windows.Forms.Padding(1, 0, 1, 1);
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Left;
            this.guna2Panel3.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(200, 48);
            this.guna2Panel3.TabIndex = 1;
            // 
            // guna2Panel4
            // 
            this.guna2Panel4.Controls.Add(this.PathTx);
            this.guna2Panel4.CustomBorderColor = System.Drawing.Color.Silver;
            this.guna2Panel4.CustomBorderThickness = new System.Windows.Forms.Padding(0, 0, 1, 1);
            this.guna2Panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel4.Location = new System.Drawing.Point(200, 0);
            this.guna2Panel4.Name = "guna2Panel4";
            this.guna2Panel4.Size = new System.Drawing.Size(569, 48);
            this.guna2Panel4.TabIndex = 2;
            // 
            // PathTx
            // 
            this.PathTx.BackColor = System.Drawing.SystemColors.Control;
            this.PathTx.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.PathTx.DefaultText = "";
            this.PathTx.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.PathTx.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.PathTx.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.PathTx.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.PathTx.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.PathTx.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.PathTx.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.PathTx.Location = new System.Drawing.Point(7, 6);
            this.PathTx.Name = "PathTx";
            this.PathTx.PlaceholderText = "请填写文件夹路径...";
            this.PathTx.SelectedText = "";
            this.PathTx.Size = new System.Drawing.Size(556, 36);
            this.PathTx.TabIndex = 0;
            // 
            // TitleLb
            // 
            this.TitleLb.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TitleLb.Location = new System.Drawing.Point(3, 6);
            this.TitleLb.Name = "TitleLb";
            this.TitleLb.Size = new System.Drawing.Size(191, 36);
            this.TitleLb.TabIndex = 0;
            this.TitleLb.Text = "测试";
            this.TitleLb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FileOpenBtn
            // 
            this.FileOpenBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.FileOpenBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.FileOpenBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.FileOpenBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.FileOpenBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.FileOpenBtn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FileOpenBtn.ForeColor = System.Drawing.Color.White;
            this.FileOpenBtn.Image = ((System.Drawing.Image)(resources.GetObject("FileOpenBtn.Image")));
            this.FileOpenBtn.ImageSize = new System.Drawing.Size(30, 30);
            this.FileOpenBtn.Location = new System.Drawing.Point(9, 6);
            this.FileOpenBtn.Name = "FileOpenBtn";
            this.FileOpenBtn.Size = new System.Drawing.Size(46, 36);
            this.FileOpenBtn.TabIndex = 1;
            this.FileOpenBtn.TabStop = false;
            this.FileOpenBtn.Click += new System.EventHandler(this.FileOpenBtn_Click);
            // 
            // PathRowControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.guna2Panel2);
            this.Name = "PathRowControl";
            this.Size = new System.Drawing.Size(844, 48);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel4;
        private Guna.UI2.WinForms.Guna2TextBox PathTx;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private System.Windows.Forms.Label TitleLb;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2Button FileOpenBtn;
    }
}
