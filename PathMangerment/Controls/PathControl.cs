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
    public partial class PathControl : UserControl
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

        private string _path = "";

        public PathControl()
        {
            InitializeComponent();

            try
            {
                //读取路径管理的总初始路径地址，后面才可以用这个读出来的地址去管理其余的路劲
                var pathModels = PathHandleFactory.Create<PathHandle>().UploadPaths<ModelPath>(Application.StartupPath + "\\Path.xml");
                //将读取到的路径集合的第一组元素的路径地址赋值给静态路径
                _path = pathModels[0].Path;
                //将读取到的路径集合赋值给UI显示
                PathCtrl.Path = pathModels[0].Path;
                PathCtrl.Name = pathModels[0].Name;

                //根据总的初始路径，读取其余的路径集合并存在models中
                var models = PathHandleFactory.Create<PathHandle>().UploadPaths<ModelPath>(_path);

                //判断其余路径集合是否为空
                if (models != null)
                {
                    CreatePathControl(models);
                }
            }
            catch (Exception ex )
            {
                SysInfoAcquisition.GetInstance().WriteInfo(1, $"读取路径失败...异常原因:{ex.Message}");
            }
        }

        /// <summary>
        /// 创建路径控件
        /// </summary>
        /// <param name="models">路径实体类集合</param>
        private void CreatePathControl(List<ModelPath> models)
        {
            for (int i = 0; i < models.Count; i++)
            {
                PathRowControl pathRowControl1 = new PathRowControl();
                pathRowControl1.Dock = System.Windows.Forms.DockStyle.Top;
                pathRowControl1.Location = new System.Drawing.Point(0, 0);
                pathRowControl1.Name = "pathRowControl1";
                pathRowControl1.Size = new System.Drawing.Size(870, 48);
                pathRowControl1.TabIndex = i;
                pathRowControl1.TitleName = models[i].Name;
                pathRowControl1.Path = models[i].Path;
                pathRowControl1.Token = models[i].Token;

                PathCtrlPanel.Controls.Add(pathRowControl1);
            }
        }

        private void PathControl_Load(object sender, EventArgs e)
        {
            //因为路径实体类有好多，比如数据库路径，通讯路径等等，所以要用集合来存储，实例化路劲集合
            List<ModelPath> pathModels = new List<ModelPath>();
            pathModels.Add(PathCtrl.GetPath());
            PathHandleFactory.Create<PathHandle>().DownLoadPaths<ModelPath>(pathModels, Application.StartupPath + "\\Path.xml");

        }

        private void ConfigBtn_Click(object sender, EventArgs e)
        {
            if (CancelEventage != null) CancelEventage();
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            int width = guna2Panel1.Width;
            ConfigBtn.Location = new Point(width / 2 - 20 - ConfigBtn.Width, ConfigBtn.Location.Y);
            CancelBtn.Location = new Point(width / 2 + 20, ConfigBtn.Location.Y);
        }
    }
}
