namespace PurviewManagement
{
    partial class ViewPurview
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
            this.controlPr1 = new PurviewManagement.ControlPr();
            this.SuspendLayout();
            // 
            // controlPr1
            // 
            this.controlPr1.Location = new System.Drawing.Point(-5, 3);
            this.controlPr1.Margin = new System.Windows.Forms.Padding(5);
            this.controlPr1.Name = "controlPr1";
            this.controlPr1.Size = new System.Drawing.Size(1284, 792);
            this.controlPr1.TabIndex = 0;
            this.controlPr1.Load += new System.EventHandler(this.controlPr1_Load);
            // 
            // ViewPurview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1284, 792);
            this.Controls.Add(this.controlPr1);
            this.Name = "ViewPurview";
            this.Text = "ViewPurview";
            this.ResumeLayout(false);

        }

        #endregion

        private ControlPr controlPr1;
    }
}