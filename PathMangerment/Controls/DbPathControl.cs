using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PathMangerment
{

    
    public partial class DbPathControl : UserControl
    {
        /// <summary>
        /// 配置确认委托
        /// </summary>
        public delegate void CallBackConfig();
        /// <summary>
        /// 取消确认委托
        /// </summary>
        public delegate void CallBaclCancel();
        /// <summary>
        /// 配置事件
        /// </summary>
        public event CallBackConfig ConfigEventage;
        /// <summary>
        /// 取消事件
        /// </summary>
        public event CallBaclCancel CancelEventage;

        public string Path
        {
            get { return _path; }
            set { _path = value; }
        }

        private string _path = "";

        public DbPathControl()
        {
            InitializeComponent();

        }

        public void CreatePathControl(List<ModelDbPath> models)
        {
            for(int i=0;i< models.Count; i++)
            {
                DbPathRowControl pathRowControl1 = new DbPathRowControl();
                pathRowControl1.Dock = System.Windows.Forms.DockStyle.Top;
                pathRowControl1.Location = new System.Drawing.Point(0, 0);
                pathRowControl1.Name = "pathRowControl1";
                pathRowControl1.Size = new System.Drawing.Size(870, 48);
                pathRowControl1.TabIndex = i;
                pathRowControl1.SetModel(models[i]);

                PathCtrlPanel.Controls.Add(pathRowControl1);

            }
        }

        private void ConfigBtn_Click(object sender, EventArgs e)
        {

            List<ModelDbPath> models = new List<ModelDbPath>();
                        
            foreach(Control c in PathCtrlPanel.Controls)
            {
                if(c is DbPathRowControl)
                {
                    models.Add(((DbPathRowControl)c).GetModel());
                }
            }

            PathHandleFactory.Create<PathHandleDb>().DownLoadPaths<ModelDbPath>(models, _path);

            if (ConfigEventage != null) ConfigEventage();

            SysInfoAcquisition.GetInstance().WriteInfo(0,$"数据库配置了新的路径...");
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            if (CancelEventage != null) CancelEventage();
        }

        private void DbPathControl_Load(object sender, EventArgs e)
        {
            int width = guna2Panel1.Width;
            ConfigBtn.Location = new Point(width / 2 - 20 - ConfigBtn.Width, ConfigBtn.Location.Y);
            CancelBtn.Location = new Point(width / 2 + 20, ConfigBtn.Location.Y);

            try
            {

                var models = PathHandleFactory.Create<PathHandleDb>().UploadPaths<ModelDbPath>(_path);

                if (models != null)
                {
                    CreatePathControl(models);
                }
            }
            catch (Exception ex)
            {
                SysInfoAcquisition.GetInstance().WriteInfo(1,$"读取路径失败...异常原因:{ex.Message}");
            }
        }
    }
}
