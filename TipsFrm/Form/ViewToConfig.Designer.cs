
namespace TipsFrm
{
    partial class ViewToConfig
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
            this.ConfinTab = new Guna.UI2.WinForms.Guna2TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.ConfinTab112 = new System.Windows.Forms.TabPage();
            this.ConfinTab.SuspendLayout();
            this.SuspendLayout();
            // 
            // ConfinTab
            // 
            this.ConfinTab.Controls.Add(this.tabPage1);
            this.ConfinTab.Controls.Add(this.ConfinTab112);
            this.ConfinTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ConfinTab.ItemSize = new System.Drawing.Size(180, 40);
            this.ConfinTab.Location = new System.Drawing.Point(0, 0);
            this.ConfinTab.Name = "ConfinTab";
            this.ConfinTab.SelectedIndex = 0;
            this.ConfinTab.Size = new System.Drawing.Size(991, 610);
            this.ConfinTab.TabButtonHoverState.BorderColor = System.Drawing.Color.Empty;
            this.ConfinTab.TabButtonHoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.ConfinTab.TabButtonHoverState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.ConfinTab.TabButtonHoverState.ForeColor = System.Drawing.Color.White;
            this.ConfinTab.TabButtonHoverState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.ConfinTab.TabButtonIdleState.BorderColor = System.Drawing.Color.Empty;
            this.ConfinTab.TabButtonIdleState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.ConfinTab.TabButtonIdleState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.ConfinTab.TabButtonIdleState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(160)))), ((int)(((byte)(167)))));
            this.ConfinTab.TabButtonIdleState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.ConfinTab.TabButtonSelectedState.BorderColor = System.Drawing.Color.Empty;
            this.ConfinTab.TabButtonSelectedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(37)))), ((int)(((byte)(49)))));
            this.ConfinTab.TabButtonSelectedState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.ConfinTab.TabButtonSelectedState.ForeColor = System.Drawing.Color.White;
            this.ConfinTab.TabButtonSelectedState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(132)))), ((int)(((byte)(255)))));
            this.ConfinTab.TabButtonSize = new System.Drawing.Size(180, 40);
            this.ConfinTab.TabIndex = 0;
            this.ConfinTab.TabMenuBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.ConfinTab.TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.HorizontalTop;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 44);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(983, 562);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // ConfinTab112
            // 
            this.ConfinTab112.Location = new System.Drawing.Point(4, 44);
            this.ConfinTab112.Name = "ConfinTab112";
            this.ConfinTab112.Padding = new System.Windows.Forms.Padding(3);
            this.ConfinTab112.Size = new System.Drawing.Size(983, 562);
            this.ConfinTab112.TabIndex = 1;
            this.ConfinTab112.Text = "tabPage2";
            this.ConfinTab112.UseVisualStyleBackColor = true;
            // 
            // ViewToConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(991, 610);
            this.Controls.Add(this.ConfinTab);
            this.Name = "ViewToConfig";
            this.Text = "ViewToConfig";
            this.Load += new System.EventHandler(this.ViewToConfig_Load);
            this.ConfinTab.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2TabControl ConfinTab;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage ConfinTab112;
    }
}