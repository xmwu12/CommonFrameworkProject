namespace TipsFrm
{
    partial class ConfigCotrol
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigCotrol));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pageSel = new HZH_Controls.Controls.UCPagerControl2();
            this.guna2Panel4 = new Guna.UI2.WinForms.Guna2Panel();
            this.DgvShow = new Guna.UI2.WinForms.Guna2DataGridView();
            this.guna2GradientPanel1 = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.SeachTx = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2Panel11 = new Guna.UI2.WinForms.Guna2Panel();
            this.HighCb = new Guna.UI2.WinForms.Guna2CheckBox();
            this.MiddleCb = new Guna.UI2.WinForms.Guna2CheckBox();
            this.lowCb = new Guna.UI2.WinForms.Guna2CheckBox();
            this.LevelPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.RefreshBtn = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel8 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.SeachBtn = new Guna.UI2.WinForms.Guna2Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SaveBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.OutputBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.IntputBtn = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvShow)).BeginInit();
            this.guna2GradientPanel1.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            this.guna2Panel11.SuspendLayout();
            this.LevelPanel.SuspendLayout();
            this.guna2Panel8.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageSel
            // 
            this.pageSel.BackColor = System.Drawing.Color.White;
            this.pageSel.DataSource = ((System.Collections.Generic.List<object>)(resources.GetObject("pageSel.DataSource")));
            this.pageSel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageSel.Location = new System.Drawing.Point(0, 0);
            this.pageSel.Name = "pageSel";
            this.pageSel.PageCount = 0;
            this.pageSel.PageIndex = 1;
            this.pageSel.PageModel = HZH_Controls.Controls.PageModel.Soure;
            this.pageSel.PageSize = 10;
            this.pageSel.Size = new System.Drawing.Size(941, 45);
            this.pageSel.StartIndex = 0;
            this.pageSel.TabIndex = 6;
            this.pageSel.pageChangeEventHandler += new HZH_Controls.Controls._pageChangeEventHandler(this.pageSel_pageChangeEventHandler);
            // 
            // guna2Panel4
            // 
            this.guna2Panel4.Controls.Add(this.DgvShow);
            this.guna2Panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel4.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel4.Name = "guna2Panel4";
            this.guna2Panel4.Size = new System.Drawing.Size(941, 455);
            this.guna2Panel4.TabIndex = 2;
            // 
            // DgvShow
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.DgvShow.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DgvShow.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DgvShow.ColumnHeadersHeight = 4;
            this.DgvShow.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvShow.DefaultCellStyle = dataGridViewCellStyle3;
            this.DgvShow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvShow.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DgvShow.Location = new System.Drawing.Point(0, 0);
            this.DgvShow.Name = "DgvShow";
            this.DgvShow.RowHeadersVisible = false;
            this.DgvShow.RowTemplate.Height = 23;
            this.DgvShow.Size = new System.Drawing.Size(941, 455);
            this.DgvShow.TabIndex = 0;
            this.DgvShow.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.DgvShow.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.DgvShow.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.DgvShow.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.DgvShow.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.DgvShow.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.DgvShow.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DgvShow.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.DgvShow.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.DgvShow.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.DgvShow.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.DgvShow.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.DgvShow.ThemeStyle.HeaderStyle.Height = 4;
            this.DgvShow.ThemeStyle.ReadOnly = false;
            this.DgvShow.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.DgvShow.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DgvShow.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.DgvShow.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.DgvShow.ThemeStyle.RowsStyle.Height = 23;
            this.DgvShow.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DgvShow.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // guna2GradientPanel1
            // 
            this.guna2GradientPanel1.Controls.Add(this.guna2Panel4);
            this.guna2GradientPanel1.Controls.Add(this.guna2Panel3);
            this.guna2GradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GradientPanel1.Location = new System.Drawing.Point(0, 84);
            this.guna2GradientPanel1.Name = "guna2GradientPanel1";
            this.guna2GradientPanel1.Size = new System.Drawing.Size(941, 500);
            this.guna2GradientPanel1.TabIndex = 5;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.Controls.Add(this.pageSel);
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.guna2Panel3.Location = new System.Drawing.Point(0, 455);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(941, 45);
            this.guna2Panel3.TabIndex = 1;
            // 
            // SeachTx
            // 
            this.SeachTx.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.SeachTx.DefaultText = "";
            this.SeachTx.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.SeachTx.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.SeachTx.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.SeachTx.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.SeachTx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SeachTx.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.SeachTx.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.SeachTx.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.SeachTx.Location = new System.Drawing.Point(0, 0);
            this.SeachTx.Name = "SeachTx";
            this.SeachTx.PlaceholderText = "";
            this.SeachTx.SelectedText = "";
            this.SeachTx.Size = new System.Drawing.Size(368, 45);
            this.SeachTx.TabIndex = 1;
            // 
            // guna2Panel11
            // 
            this.guna2Panel11.Controls.Add(this.SeachTx);
            this.guna2Panel11.CustomBorderThickness = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.guna2Panel11.Dock = System.Windows.Forms.DockStyle.Left;
            this.guna2Panel11.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel11.Name = "guna2Panel11";
            this.guna2Panel11.Size = new System.Drawing.Size(368, 45);
            this.guna2Panel11.TabIndex = 3;
            // 
            // HighCb
            // 
            this.HighCb.AutoSize = true;
            this.HighCb.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.HighCb.CheckedState.BorderRadius = 0;
            this.HighCb.CheckedState.BorderThickness = 0;
            this.HighCb.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.HighCb.Font = new System.Drawing.Font("宋体", 9F);
            this.HighCb.Location = new System.Drawing.Point(149, 16);
            this.HighCb.Name = "HighCb";
            this.HighCb.Size = new System.Drawing.Size(48, 16);
            this.HighCb.TabIndex = 2;
            this.HighCb.Text = "重度";
            this.HighCb.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.HighCb.UncheckedState.BorderRadius = 0;
            this.HighCb.UncheckedState.BorderThickness = 0;
            this.HighCb.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.HighCb.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // MiddleCb
            // 
            this.MiddleCb.AutoSize = true;
            this.MiddleCb.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.MiddleCb.CheckedState.BorderRadius = 0;
            this.MiddleCb.CheckedState.BorderThickness = 0;
            this.MiddleCb.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.MiddleCb.Font = new System.Drawing.Font("宋体", 9F);
            this.MiddleCb.Location = new System.Drawing.Point(78, 16);
            this.MiddleCb.Name = "MiddleCb";
            this.MiddleCb.Size = new System.Drawing.Size(48, 16);
            this.MiddleCb.TabIndex = 1;
            this.MiddleCb.Text = "一般";
            this.MiddleCb.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.MiddleCb.UncheckedState.BorderRadius = 0;
            this.MiddleCb.UncheckedState.BorderThickness = 0;
            this.MiddleCb.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.MiddleCb.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // lowCb
            // 
            this.lowCb.AutoSize = true;
            this.lowCb.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.lowCb.CheckedState.BorderRadius = 0;
            this.lowCb.CheckedState.BorderThickness = 0;
            this.lowCb.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.lowCb.Location = new System.Drawing.Point(9, 16);
            this.lowCb.Name = "lowCb";
            this.lowCb.Size = new System.Drawing.Size(48, 16);
            this.lowCb.TabIndex = 0;
            this.lowCb.Tag = "0";
            this.lowCb.Text = "轻度";
            this.lowCb.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.lowCb.UncheckedState.BorderRadius = 0;
            this.lowCb.UncheckedState.BorderThickness = 0;
            this.lowCb.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.lowCb.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // LevelPanel
            // 
            this.LevelPanel.Controls.Add(this.HighCb);
            this.LevelPanel.Controls.Add(this.MiddleCb);
            this.LevelPanel.Controls.Add(this.lowCb);
            this.LevelPanel.CustomBorderThickness = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.LevelPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.LevelPanel.Location = new System.Drawing.Point(368, 0);
            this.LevelPanel.Name = "LevelPanel";
            this.LevelPanel.Size = new System.Drawing.Size(202, 45);
            this.LevelPanel.TabIndex = 6;
            // 
            // RefreshBtn
            // 
            this.RefreshBtn.BorderRadius = 3;
            this.RefreshBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.RefreshBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.RefreshBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.RefreshBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.RefreshBtn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.RefreshBtn.ForeColor = System.Drawing.Color.White;
            this.RefreshBtn.Image = ((System.Drawing.Image)(resources.GetObject("RefreshBtn.Image")));
            this.RefreshBtn.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.RefreshBtn.Location = new System.Drawing.Point(114, 3);
            this.RefreshBtn.Name = "RefreshBtn";
            this.RefreshBtn.Size = new System.Drawing.Size(109, 37);
            this.RefreshBtn.TabIndex = 2;
            this.RefreshBtn.Text = "刷新";
            this.RefreshBtn.Click += new System.EventHandler(this.RefreshBtn_Click);
            // 
            // guna2Panel8
            // 
            this.guna2Panel8.Controls.Add(this.guna2Panel2);
            this.guna2Panel8.Controls.Add(this.LevelPanel);
            this.guna2Panel8.Controls.Add(this.guna2Panel11);
            this.guna2Panel8.CustomBorderColor = System.Drawing.Color.Silver;
            this.guna2Panel8.CustomBorderThickness = new System.Windows.Forms.Padding(0, 0, 1, 1);
            this.guna2Panel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel8.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel8.Name = "guna2Panel8";
            this.guna2Panel8.Size = new System.Drawing.Size(941, 45);
            this.guna2Panel8.TabIndex = 3;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.Controls.Add(this.RefreshBtn);
            this.guna2Panel2.Controls.Add(this.SeachBtn);
            this.guna2Panel2.CustomBorderThickness = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.guna2Panel2.Location = new System.Drawing.Point(570, 0);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(226, 45);
            this.guna2Panel2.TabIndex = 8;
            // 
            // SeachBtn
            // 
            this.SeachBtn.BorderRadius = 3;
            this.SeachBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.SeachBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.SeachBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.SeachBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.SeachBtn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.SeachBtn.ForeColor = System.Drawing.Color.White;
            this.SeachBtn.Image = ((System.Drawing.Image)(resources.GetObject("SeachBtn.Image")));
            this.SeachBtn.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.SeachBtn.Location = new System.Drawing.Point(3, 3);
            this.SeachBtn.Name = "SeachBtn";
            this.SeachBtn.Size = new System.Drawing.Size(109, 37);
            this.SeachBtn.TabIndex = 2;
            this.SeachBtn.Text = "筛选";
            this.SeachBtn.Click += new System.EventHandler(this.SeachBtn_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.guna2Panel8);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 39);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(941, 45);
            this.panel1.TabIndex = 4;
            // 
            // SaveBtn
            // 
            this.SaveBtn.Image = ((System.Drawing.Image)(resources.GetObject("SaveBtn.Image")));
            this.SaveBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.SaveBtn.Name = "SaveBtn";
            this.SaveBtn.Size = new System.Drawing.Size(52, 36);
            this.SaveBtn.Text = "保存";
            this.SaveBtn.Click += new System.EventHandler(this.SaveBtn_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 39);
            // 
            // OutputBtn
            // 
            this.OutputBtn.Image = ((System.Drawing.Image)(resources.GetObject("OutputBtn.Image")));
            this.OutputBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.OutputBtn.Name = "OutputBtn";
            this.OutputBtn.Size = new System.Drawing.Size(52, 36);
            this.OutputBtn.Text = "导出";
            this.OutputBtn.Click += new System.EventHandler(this.OutputBtn_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // IntputBtn
            // 
            this.IntputBtn.Image = ((System.Drawing.Image)(resources.GetObject("IntputBtn.Image")));
            this.IntputBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.IntputBtn.Name = "IntputBtn";
            this.IntputBtn.Size = new System.Drawing.Size(52, 36);
            this.IntputBtn.Text = "导入";
            this.IntputBtn.Click += new System.EventHandler(this.IntputBtn_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.IntputBtn,
            this.toolStripSeparator1,
            this.OutputBtn,
            this.toolStripSeparator3,
            this.SaveBtn});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(941, 39);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.toolStrip1);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(941, 39);
            this.guna2Panel1.TabIndex = 3;
            // 
            // ConfigCotrol
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.guna2GradientPanel1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.guna2Panel1);
            this.Name = "ConfigCotrol";
            this.Size = new System.Drawing.Size(941, 584);
            this.Load += new System.EventHandler(this.ConfigCotrol_Load);
            this.guna2Panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvShow)).EndInit();
            this.guna2GradientPanel1.ResumeLayout(false);
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel11.ResumeLayout(false);
            this.LevelPanel.ResumeLayout(false);
            this.LevelPanel.PerformLayout();
            this.guna2Panel8.ResumeLayout(false);
            this.guna2Panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private HZH_Controls.Controls.UCPagerControl2 pageSel;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel4;
        private Guna.UI2.WinForms.Guna2DataGridView DgvShow;
        private Guna.UI2.WinForms.Guna2GradientPanel guna2GradientPanel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private Guna.UI2.WinForms.Guna2TextBox SeachTx;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel11;
        private Guna.UI2.WinForms.Guna2CheckBox HighCb;
        private Guna.UI2.WinForms.Guna2CheckBox MiddleCb;
        private Guna.UI2.WinForms.Guna2CheckBox lowCb;
        private Guna.UI2.WinForms.Guna2Panel LevelPanel;
        private Guna.UI2.WinForms.Guna2Button RefreshBtn;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel8;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2Button SeachBtn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStripButton SaveBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton OutputBtn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton IntputBtn;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
    }
}
