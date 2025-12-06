
namespace PathMangerment
{
    partial class DbPathControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DbPathControl));
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.ConfigBtn = new Guna.UI2.WinForms.Guna2Button();
            this.CancelBtn = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.PathCtrlPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.ConfigBtn);
            this.guna2Panel1.Controls.Add(this.CancelBtn);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 592);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1045, 57);
            this.guna2Panel1.TabIndex = 0;
            // 
            // ConfigBtn
            // 
            this.ConfigBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ConfigBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ConfigBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ConfigBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ConfigBtn.FillColor = System.Drawing.Color.Silver;
            this.ConfigBtn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ConfigBtn.ForeColor = System.Drawing.Color.Black;
            this.ConfigBtn.Image = ((System.Drawing.Image)(resources.GetObject("ConfigBtn.Image")));
            this.ConfigBtn.Location = new System.Drawing.Point(307, 6);
            this.ConfigBtn.Name = "ConfigBtn";
            this.ConfigBtn.Size = new System.Drawing.Size(122, 42);
            this.ConfigBtn.TabIndex = 5;
            this.ConfigBtn.Text = "配置Config";
            this.ConfigBtn.Click += new System.EventHandler(this.ConfigBtn_Click);
            // 
            // CancelBtn
            // 
            this.CancelBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.CancelBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.CancelBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.CancelBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.CancelBtn.FillColor = System.Drawing.Color.Silver;
            this.CancelBtn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.CancelBtn.ForeColor = System.Drawing.Color.Black;
            this.CancelBtn.Image = ((System.Drawing.Image)(resources.GetObject("CancelBtn.Image")));
            this.CancelBtn.Location = new System.Drawing.Point(441, 7);
            this.CancelBtn.Name = "CancelBtn";
            this.CancelBtn.Size = new System.Drawing.Size(122, 42);
            this.CancelBtn.TabIndex = 6;
            this.CancelBtn.Text = "取消Cancel";
            this.CancelBtn.Click += new System.EventHandler(this.CancelBtn_Click);
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.Controls.Add(this.PathCtrlPanel);
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel2.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(1045, 592);
            this.guna2Panel2.TabIndex = 1;
            // 
            // PathCtrlPanel
            // 
            this.PathCtrlPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PathCtrlPanel.Location = new System.Drawing.Point(0, 0);
            this.PathCtrlPanel.Name = "PathCtrlPanel";
            this.PathCtrlPanel.Size = new System.Drawing.Size(1045, 592);
            this.PathCtrlPanel.TabIndex = 2;
            // 
            // DbPathControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.guna2Panel2);
            this.Controls.Add(this.guna2Panel1);
            this.Name = "DbPathControl";
            this.Size = new System.Drawing.Size(1045, 649);
            this.Load += new System.EventHandler(this.DbPathControl_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Button ConfigBtn;
        private Guna.UI2.WinForms.Guna2Button CancelBtn;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2Panel PathCtrlPanel;
    }
}
