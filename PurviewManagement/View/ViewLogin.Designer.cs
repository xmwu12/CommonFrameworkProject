namespace PurviewManagement
{
    partial class ViewLogin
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
            this.controlLogin1 = new PurviewManagement.ControlLogin();
            this.SuspendLayout();
            // 
            // controlLogin1
            // 
            this.controlLogin1.Location = new System.Drawing.Point(0, 0);
            this.controlLogin1.Margin = new System.Windows.Forms.Padding(5);
            this.controlLogin1.Name = "controlLogin1";
            this.controlLogin1.Size = new System.Drawing.Size(631, 226);
            this.controlLogin1.TabIndex = 0;
            this.controlLogin1.Load += new System.EventHandler(this.controlLogin1_Load);
            // 
            // ViewLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(636, 241);
            this.Controls.Add(this.controlLogin1);
            this.Name = "ViewLogin";
            this.Text = "ViewLogin";
            this.ResumeLayout(false);

        }

        #endregion

        private ControlLogin controlLogin1;
    }
}