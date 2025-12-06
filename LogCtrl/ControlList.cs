using LogCtrl.BLL.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LogCtrl
{
    public partial class ControlList : UserControl
    {
        #region 私有字段
        /// <summary>
        /// 图片列表
        /// </summary>
        private ImageList imageList = new ImageList();

        /// <summary>
        /// 日志内容
        /// </summary>
        private static string _logText = "";

        /// <summary>
        /// 日志队列
        /// </summary>
        private Queue<ModelLog> _queueLog = new Queue<ModelLog>();

        /// <summary>
        /// 日志显示线程
        /// </summary>
        private Thread getLogThread = null;
        #endregion

        #region 控件属性
        [Description("日志字体"), Category("日志选项")]
        private Font _logFont = new Font("Segoe UI", 9f);
        public Font LogFont
        {
            get { return _logFont; }
            set { _logFont = value; }
        }

        [Description("背景颜色"), Category("日志选项")]
        private Color _logBackColor = Color.White;
        public Color LogBackColor
        {
            get { return _logBackColor; }
            set { _logBackColor = value; }
        }

        [Description("最大显示行"), Category("日志选项")]
        private int _maxLine = 50;
        public int MaxLine
        {
            get { return _maxLine; }
            set { _maxLine = value; }
        }

        /// <summary>
        /// 日志处理接口
        /// </summary>
        public IHandleLog ICurLogHandle { get; set; }

        #endregion

        #region 构造函数
        public ControlList()
        {
            InitializeComponent();
        }
        #endregion

        #region 通用方法

        /// <summary>
        /// 获取日志
        /// </summary>
        /// <param name="level"></param>
        /// <param name="msg"></param>
        public void GetLog(EmStatue level, string msg)
        {
            ModelLog log = new ModelLog() { Time = DateTime.Now, Statue = level, Msg = msg };
            _queueLog.Enqueue(log);
        }

        /// <summary>
        /// 更新树列表
        /// </summary>
        public void UpdateTreeView()
        {
            object select = new object();
            if (treeView1.SelectedNode != null)
            {
                //记录选择节点
                select = treeView1.SelectedNode.Tag;
            }
            else
            {
                select = "";
            }

            treeView1.BeginUpdate();
            treeView1.Nodes.Clear();

            for (int i = 0; i < ICurLogHandle.GetRecordText().Count; i++)
            {
                var log = ICurLogHandle.GetRecordText()[i];
                string statue = "";
                switch (log.Statue)
                {
                    case EmStatue.Debug:
                        statue = "信息";
                        break;
                    case EmStatue.Info:
                        statue = "信息";
                        break;
                    case EmStatue.Error:
                        statue = "错误";
                        break;
                    case EmStatue.Warn:
                        statue = "警告";
                        break;
                }

                TreeNode rootNode = treeView1.Nodes.Add($"[{log.Time.ToString("yyyy/MM/dd HH:mm:ss")}]     [{statue}]     {log.Msg}");
                rootNode.Tag = Guid.NewGuid();
                rootNode.ImageKey = statue; // 使用ImageList中的图标
                rootNode.SelectedImageKey = statue; // 选中时的图标
            }
        }

        /// <summary>
        /// 配置
        /// </summary>
        public void Config()
        {
            if (ICurLogHandle != null)
            {
                UpdateTreeView();

                ICurLogHandle.GetNewLogEvent += new CallBackGetNewLog(GetLog);

                getLogThread = new Thread(() =>
                {
                    while (true)
                    {

                        if (_queueLog.Count > 0)
                        {
                            var log = _queueLog.Dequeue();

                            this.Invoke(new Action(() =>
                            {
                                treeView1.BeginUpdate();

                                string statue = "";
                                switch (log.Statue)
                                {
                                    case EmStatue.Debug:
                                        statue = "信息";
                                        break;
                                    case EmStatue.Info:
                                        statue = "信息";
                                        break;
                                    case EmStatue.Error:
                                        statue = "错误";
                                        break;
                                    case EmStatue.Warn:
                                        statue = "警告";
                                        break;
                                }

                                TreeNode rootNode = treeView1.Nodes.Add($"[{log.Time.ToString("yyyy/MM/dd HH:mm:ss")}]     [{statue}]     {log.Msg}");
                                rootNode.Tag = Guid.NewGuid();
                                rootNode.ImageKey = statue; // 使用ImageList中的图标
                                rootNode.SelectedImageKey = statue; // 选中时的图标

                                if (treeView1.Nodes.Count > MaxLine)
                                {
                                    for (int i = 0; i < treeView1.Nodes.Count - MaxLine; i++)
                                    {
                                        treeView1.Nodes.RemoveAt(0);
                                    }
                                }
                                // 展开所有节点以便显示
                                treeView1.ExpandAll();
                                treeView1.EndUpdate();
                                treeView1.SelectedNode = rootNode;
                            }));
                        }
                        Thread.Sleep(60);
                    }
                });
                getLogThread.IsBackground = true;
                getLogThread.Start();
            }
        }

        /// <summary>
        /// 清除日志事件
        /// </summary>
        public void ClearLogEvent()
        {
            if (ICurLogHandle == null) return;
            try
            {
                ICurLogHandle.GetNewLogEvent -= new CallBackGetNewLog(GetLog);

            }
            catch
            {

            }

            if (getLogThread != null) getLogThread.Abort();
        }

        #endregion

        #region 通用事件

        /// <summary>
        /// ControlList加载事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ControlList_Load(object sender, EventArgs e)
        {
            treeView1.ImageList = imageList;
            // 设置ImageList的图像尺寸
            imageList.ImageSize = new Size(16, 16); // 设置图像的大小
            imageList.Images.Add("信息", Properties.Resources.信息_11_); // 使用资源中的图标
            imageList.Images.Add("警告", Properties.Resources.警告_5_);
            imageList.Images.Add("错误", Properties.Resources.报警);

            if (ICurLogHandle != null)
            {
                UpdateTreeView();

                ICurLogHandle.GetNewLogEvent += new CallBackGetNewLog(GetLog);
            }
        }

        #endregion
    }
}

