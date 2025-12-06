using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Sockets;
using Config;
using CommonMethod;
using System.Runtime.InteropServices;

namespace TcpipConnect
{
    public partial class TcpipControl : UserControl
    {


        /// <summary>
        /// 服务端显示DGV
        /// </summary>
        private DgvCreate _seversdgvCreate;
        /// <summary>
        /// 客户端显示DGV
        /// </summary>
        private DgvCreate _clientsdgvCreate;


        /// <summary>
        /// 连接服务器消息锁定
        /// </summary>
        private ModelTcpConnectServer _lockTcpConnectSever = new ModelTcpConnectServer();
        /// <summary>
        /// 客户端IP锁定
        /// </summary>
        private string _lockClientIp = "";


        /// <summary>
        /// 配置路径
        /// </summary>
        private string _configPath = string.Format("{0}\\SeversConfig.json", Application.StartupPath);
        /// <summary>
        /// 获取用户配置接口
        /// </summary>
        private IUserGetConfig<ModelConfig> _userGetConfig;
        /// <summary>
        /// 设置用户配置接口
        /// </summary>
        private IUserSetConfig<ModelConfig> _userSetConfig;


        /// <summary>
        /// 客户端连接->多服务端
        /// </summary>
        private TcpIpSocketClients _clientToSevers = new TcpIpSocketClients();
        /// <summary>
        /// 客户端连接->多服务端
        /// </summary>
        public TcpIpSocketClients ClientToSevers
        {
            get { return _clientToSevers; }
            set { _clientToSevers = value; }
        }

        /// <summary>
        /// 服务端监听->多客户端
        /// </summary>
        private TcpIpSocketServer _severToClients = new TcpIpSocketServer();
        /// <summary>
        /// 服务端监听->多客户端
        /// </summary>
        public TcpIpSocketServer SeverToClients
        {
            get { return _severToClients; }
            set { _severToClients = value; }
        }



        /// <summary>
        /// 是否隐藏服务端
        /// </summary>
        private bool _isHideSever;
        [Description("是否隐藏服务端"), Category("配置")]
        public bool IsHideSever
        {
            get { return _isHideSever; }
            set
            {
                _isHideSever = value;
                if (value)
                {
                    ClientPanel.Visible = false;
                }
                else
                {
                    ClientPanel.Visible = true;
                }
            }
        }

        /// <summary>
        /// 是否隐藏客户端
        /// </summary>
        private bool _isHideClient;
        [Description("是否隐藏客户端"), Category("配置")]
        public bool IsHideClient
        {
            get { return _isHideClient; }
            set
            {
                _isHideClient = value;
                if (value)
                {
                    SeverPanel.Visible = false;
                }
                else
                {
                    SeverPanel.Visible = true;
                }
            }
        }

        /// <summary>
        /// 是否显示帮助
        /// </summary>
        private bool _isShowHelp;
        /// <summary>
        /// 是否显示帮助
        /// </summary>
        [Description("是否显示帮助"), Category("配置")]
        public bool IsShowHelp
        {
            get { return _isShowHelp; }
            set
            {
                _isShowHelp = value;
                if (value)
                {
                    HelpBtn.Visible = true;
                }
                else
                {
                    HelpBtn.Visible = false;
                }
            }
        }




        public TcpipControl(IUserGetConfig<ModelConfig> userGetConfig, IUserSetConfig<ModelConfig> userSetConfig)
        {
            InitializeComponent();
            _userGetConfig = userGetConfig;
            _userSetConfig = userSetConfig;
        }

        public TcpipControl()
        {
            InitializeComponent();
            //查找启动路径根目录下SeversConfig.json文件
            _configPath = string.Format("{0}\\SeversConfig.json", Application.StartupPath);
            //实例化获取配置接口
            _userGetConfig = new TcpipGetConfig(_configPath);
            //实例化设置配置接口
            _userSetConfig = new TcpipSetConfig(_configPath);
        }

        public void EndControl()
        {

        }

        private void TcpipControl_Load(object sender, EventArgs e)
        {
            //设置容器宽度
            ClientPanel.Width = this.Width / 2;
            SeverPanel.Width = this.Width / 2;

            //服务端列表配置
            IDatatable<List<ModelTcpConnectServer>, List<ModelTcpClientStatue>> iDatatable = new ServersDatatable();//table接口
            IDgvBase<DataGridView> iDgvBase = new ServersDgvBase();
            IDgvShow<DataGridView, DataTable> iDgvShow = new ServersShow();
            IColStyle<DataGridView, DataTable> iColStyle = new ServersColsStyle();
            _seversdgvCreate = new TcpIpServerGridCreate(iDatatable, iDgvBase, iColStyle, iDgvShow);

            //客户端列表配置
            IDatatable<Dictionary<string, Socket>> iDataTable1 = new ClientsDatatable();
            IDgvBase<DataGridView> iDgvBase1 = new ClientsDgvBase();
            IDgvShow<DataGridView, DataTable> iDgvShow1 = new ClientsShow();
            IColStyle<DataGridView, DataTable> iColStyle1 = new ClientsColsStyle();
            _clientsdgvCreate = new TcpIpClientGridCreate(iDataTable1, iDgvBase1, iColStyle1, iDgvShow1);

            InitCofig();
            ShowSeversDgv();
            ShowClientDgv();

            LockLb.Text = string.Format("服务器锁定:{0}", "空");

            #region 事件加载

            //存在客户端连接事件
            _severToClients.HasClientToConnectEvent += new TcpipServer.HasClientToConnectEventHandler(HasClientChange);
            //客户端断开连接
            _severToClients.ClientToDisConnectEvent += new TcpipServer.ClientToDisConnectEventHandler(HasClientChange);
            //接受数据事件加载到服务器窗口事件
            _severToClients.ReceiveDataEvent += new TcpipServer.ReceiveDataEventHandler(ReceiveFromClientDataEvent);
            //接收数据事件加载到客户端窗口事件
            _clientToSevers.ReceiveDataEvent += new TcipCilent.ReceiveDataEventHandler(ReceiveFromSeverDataEvent);
            //有服务器连接
            _clientToSevers.HasSeverToConnectEvent += new TcipCilent.HasSeverToConnectEventHandler(HasSeverConnectEvent);
            #endregion

            if (!this.IsHandleCreated) this.CreateHandle();
        }


        private void NewItemBtn_Click(object sender, EventArgs e)
        {
            ViewSeversEdit viewServers = new ViewSeversEdit(_userGetConfig.GetPath());
            viewServers.StartPosition = FormStartPosition.CenterScreen;
            //在这段代码中，ViewSeversEdit 类的 RefreshView 委托被绑定到了当前类的 ShowSeversDgv() 方法。
            //具体来说，当 ViewSeversEdit 类中的 RefreshView 委托对象不为空时，调用 RefreshView() 会执行之前绑定的 ShowSeversDgv() 方法。
            //这样可以实现在 ViewSeversEdit 类中通过调用 RefreshView() 来刷新当前类中的服务器数据网格视图的功能。
            viewServers.RefreshView = new ViewSeversEdit.DelegateRefreshView(() =>
            {
                ShowSeversDgv();
            });
            viewServers.ShowDialog();
        }

        private void ModifyBtn_Click(object sender, EventArgs e)
        {
            //获取当前选中行的ModelTcpConnectServer对象
            var model = (_seversdgvCreate as TcpIpServerGridCreate).GetCurRow(SeversDgv, _userGetConfig.GetPath());
            //如果没有选中行，则弹出提示
            if (model == null) { MessageBox.Show("当前没有选中行"); return; }

            //传入选中行的ModelTcpConnectServer对象和路径，打开编辑窗口，此时窗口数据会显示当前选中行的数据
            ViewSeversEdit viewServers = new ViewSeversEdit(model, _userGetConfig.GetPath());
            viewServers.StartPosition = FormStartPosition.CenterScreen;
            viewServers.RefreshView = new ViewSeversEdit.DelegateRefreshView(() =>
            {
                ShowSeversDgv();
            });
            viewServers.ShowDialog();

        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("是否删除？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                //获取当前选中行的ModelTcpConnectServer对象
                var model = (_seversdgvCreate as TcpIpServerGridCreate).GetCurRow(SeversDgv, _userGetConfig.GetPath());
                if (model == null) { MessageBox.Show("当前行没有被选中"); return; }

                //
                IConfig<ModelConfig> config = new JsonConfig<ModelConfig>();
                var curConfig = config.ReadConfig(_userGetConfig.GetPath());
                curConfig = curConfig == null ? new ModelConfig() : curConfig;
                //查找读取到的配置文件中是否存在该行相同的主键，返回找到的索引
                var index = curConfig.Servers.FindIndex(s => s.MainKey == model.MainKey);
                //移除指定索引处的数据
                curConfig.Servers.RemoveAt(index);
                //保存配置文件
                config.SaveConfig(curConfig, _userGetConfig.GetPath());
                //刷新DGV
                ShowSeversDgv();
            }
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            //刷新DGV
            ShowSeversDgv();
        }

        private void 本地保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FileControl file = new FileControl();
            //判断文件是否存在
            if (!file.existFileInfo(_userGetConfig.GetPath()))
            {
                //不存在则创建
                file.CreateFile(_userGetConfig.GetPath());
            }
            IConfig<ModelConfig> config = new JsonConfig<ModelConfig>();
            var curConfig = config.ReadConfig(_userGetConfig.GetPath());
            curConfig = curConfig == null ? new ModelConfig() : curConfig;
            _userSetConfig.SetConfig(curConfig, SeverIpTx.Text, SeverDstTx.Text);
            MessageBox.Show("本地保存成功");
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("是否清空", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                IConfig<ModelConfig> config = new JsonConfig<ModelConfig>();
                var curModel = new ModelConfig();
                config.SaveConfig(curModel, _userGetConfig.GetPath());
                ShowSeversDgv();
                InitCofig();
            }
        }

        /// <summary>
        /// 连接服务器按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ConnectBtn_Click(object sender, EventArgs e)
        {
            //获取当前路径下的用户配置文件
            IConfig<ModelConfig> config = new JsonConfig<ModelConfig>();
            var curConfig = config.ReadConfig(_userGetConfig.GetPath());

            _clientToSevers.InitConnect(curConfig.Servers);//根据配置文件内容初始化服务器的键值对以便于后面连接
            _clientToSevers.ConnectAllSevers();//连接所有的服务器集合中的服务器

            ShowSeversDgv();//显示服务器DGV数据

        }

        /// <summary>
        /// 断开服务器按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DisConnectBtn_Click(object sender, EventArgs e)
        {
            IConfig<ModelConfig> config = new JsonConfig<ModelConfig>();
            var curConfig = config.ReadConfig(_userGetConfig.GetPath());//获取全部服务器信息

            #region 有bug，当服务器集合被修改后，无法实时更新列表，从而导致null报错
            //TcpIpSocketClients tcpIpSocket = new TcpIpSocketClients();
            //tcpIpSocket.DisConnectAllSevers(curConfig.Servers);//断开已连接的服务器
            #endregion 
            _clientToSevers.DisConnectAllSevers();//连接需要的服务器

            ShowSeversDgv();//更新显示
        }

        /// <summary>
        /// 清除服务器文本框事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ClearToSeverTxBtn_Click(object sender, EventArgs e)
        {
            ToSeverTx.Text = "";
            ToSeverSendMsg.Text = "";
        }

        /// <summary>
        /// 客户端发送到服务端消息按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SendToSeverTxBtn_Click(object sender, EventArgs e)
        {
            if (ToSeverTx.Text.Trim() == "") { MessageBox.Show("发送消息不能为空!"); return; }
            if (_lockTcpConnectSever == null || _lockTcpConnectSever.Ip == null) { MessageBox.Show("请锁定服务器!"); return; }

            string sendMsg = "发送成功";//是否发送成功

            try
            {
                Socket socket = TcpIpSocketClients._keyToSockets[_lockTcpConnectSever.MainKey];
                // 添加对 socket 是否为空的判断，如果为空，则会保null异常
                if (socket == null)
                {
                    throw new InvalidOperationException("Socket 为空，无法发送消息!");
                }
                           
                _clientToSevers.Send(_lockTcpConnectSever, ToSeverTx.Text, socket);

                //TcpIpSocketClients tcpIpSocket = new TcpIpSocketClients();
                // tcpIpSocket.Send(_lockTcpConnectSever, ToSeverTx.Text, socket);
            }
            catch (Exception ex)
            {
                sendMsg = "发送失败";
                MessageBox.Show(string.Format("发送失败！失败原因{0}", ex.Message));
            }

            ToSeverSendMsg.AppendText(string.Format("   {0}/{1}/{2} {3}\n", DateTime.Now.ToString("yyyy-dd-MM HH:mm:ss"), _lockTcpConnectSever.Ip, ToSeverTx.Text, sendMsg));

        }

        /// <summary>
        /// 服务器发送到客户端消息按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SendToClientTxBtn_Click(object sender, EventArgs e)
        {
            if (ToClientTx.Text == "") { MessageBox.Show("发送消息不能为空"); return; }
            if (_lockClientIp == "") { MessageBox.Show("请锁定客户端再发送消息"); return; }

            TcpipServer.DelegateSendData delegateSend = new TcpipServer.DelegateSendData((data, clentName, time) =>
            {
                // 关键检查：确保控件还存在
                if (this.IsDisposed || !this.IsHandleCreated) return;  // 安全退出，不执行UI更新

                try
                {
                    this.Invoke(new Action(() =>
                    {
                        // 再次检查，因为可能在排队过程中窗体被关闭
                        if (!this.IsDisposed && this.IsHandleCreated)
                        {
                            ToClientSendMsg.AppendText(string.Format("   {0}/{1} {2}\n",
                                DateTime.Now.ToString("yyyy-dd-MM HH:mm:ss"),
                                clentName, data));
                        }
                    }));
                }
                catch (InvalidOperationException)
                {
                    // 句柄无效，忽略异常
                }
            });

            //TCPIP数据发送
            _severToClients.Send(ToClientTx.Text, _lockClientIp, delegateSend);
        }

        private void LiseningOnBtn_Click(object sender, EventArgs e)
        {
            //将当前端口号字符转换成数字
            var isExist = int.TryParse(SeverDstTx.Text, out int result);
            if (!isExist) { MessageBox.Show("当前端口号需要为数字"); return; }

            string[] nums = SeverIpTx.Text.Split('.');
            if (nums.Length != 4) { MessageBox.Show("当前IP不正确"); return; }

            //监视开始委托
            TcpipServer.DelegateMonitorStart delegateMonitorStart = new TcpipServer.DelegateMonitorStart((time) =>
            {
                lincesingTip.Text = "监听已打开" + time.ToString();
            });

            //tcpIp监视开始
            var err = _severToClients.MonitorOpen(SeverIpTx.Text, result, delegateMonitorStart);
            if (err.isErr) { MessageBox.Show(err.Msg); }
        }

        private void LiseningOffBtn_Click(object sender, EventArgs e)
        {
            //TCPIP监视关
            var err = _severToClients.MonitorClose();
            if (err.isErr) { MessageBox.Show(err.Msg); }
        }


        /// <summary>
        /// 清除客户端发送文本框事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ClearToClientTxBtn_Click(object sender, EventArgs e)
        {
            ToClientTx.Text = "";
            ToClientSendMsg.Text = "";
        }

        /// <summary>
        /// 清除服务端接收文本框事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ToSeverReceiveClearBtn_Click(object sender, EventArgs e)
        {
            ToSeverRevMsg.Text = "";
        }

        /// <summary>
        /// 清除客户端接收文本框事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ToClientReceiveClearBtn_Click(object sender, EventArgs e)
        {
            ToClientRevMsg.Text = "";
        }

        private void 监听锁定ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            (_clientsdgvCreate as TcpIpClientGridCreate).GetCurRow(ClientsDgv, _severToClients, out var ip);
            _lockClientIp = ip;
            guna2GroupBox6.Text = string.Format("当前连接 锁定IP:{0}", _lockClientIp);
        }

        private void 消息锁定ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _lockTcpConnectSever = (_seversdgvCreate as TcpIpServerGridCreate).GetCurRow(SeversDgv, _userGetConfig.GetPath());
            if (_lockTcpConnectSever == null) { MessageBox.Show("当前没有选中行"); return; }
            LockLb.Text = string.Format("服务器锁定:{0}", _lockTcpConnectSever.Ip);
        }


        /// <summary>
        /// 初始化服务器配置，只有在初始化控件、清除控件数据、加载配置数据时调用
        /// </summary>
        private void InitCofig()
        {
            try
            {
                var curConfig = _userGetConfig.GetConfig();
                _clientToSevers.InitConnect(curConfig.Servers);
                SeverIpTx.Text = curConfig.ServerConnectClient.Ip;
                SeverDstTx.Text = curConfig.ServerConnectClient.Dst.ToString();

                if (_severToClients.IsMonitorOpen)
                {
                    lincesingTip.Text = "监听已打开";
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// 初始化服务器DGV
        /// </summary>
        private void InitSeversDgv()
        {
            (_seversdgvCreate as TcpIpServerGridCreate).CreateDt(_userGetConfig.GetConfig().Servers);//创建datatable
            (_seversdgvCreate as TcpIpServerGridCreate).DgvBase(SeversDgv);//DGV基础配置
            (_seversdgvCreate as TcpIpServerGridCreate).DgvColStyle(SeversDgv);//DGV列样式
        }

        /// <summary>
        /// 显示服务器DGV
        /// </summary>
        private void ShowSeversDgv()
        {
            InitSeversDgv();
            (_seversdgvCreate as TcpIpServerGridCreate).DgvShow(SeversDgv, "");
        }
        /// <summary>
        /// 初始化客户端列表DGV
        /// </summary>
        private void InitClientDgv()
        {
            (_clientsdgvCreate as TcpIpClientGridCreate).CreateDt(_severToClients);//创建DT
            (_clientsdgvCreate as TcpIpClientGridCreate).DgvBase(ClientsDgv);//DGV基础配置
            (_clientsdgvCreate as TcpIpClientGridCreate).DgvColStyle(ClientsDgv);//DGV列样式
        }

        /// <summary>
        /// 显示客户端列表DGV
        /// </summary>
        private void ShowClientDgv()
        {
            InitClientDgv();
            (_clientsdgvCreate as TcpIpClientGridCreate).DgvShow(ClientsDgv, "");
        }

        /// <summary>
        /// 有客户端连接事件
        /// </summary>
        /// <param name="keys"></param>
        /// <param name="ip"></param>
        /// <param name="time"></param>
        private void HasClientChange(Dictionary<string, Socket> keys, string ip, DateTime time)
        {
            if (this.InvokeRequired)  // 检查是否需要跨线程调用，就算不是跨线程，用Invoke也不会出错，所以一般有疑问的地方就直接用invoke去调用
            {
                // 在非UI线程，需要Invoke
                this.Invoke(new Action(() =>
                {
                    ShowClientDgv();
                }));
            }
            else
            {
                // 在UI线程，可以直接调用
                ShowClientDgv();
            }
        }

        /// <summary>
        /// 有服务器连接
        /// </summary>
        private void HasSeverConnectEvent(ModelTcpConnectServer tcpConnectSever)
        {
            this.Invoke(new Action(() =>
            {
                ShowSeversDgv();
            }));

        }

        /// <summary>
        /// 接收来自客户端的信息事件
        /// </summary>
        private void ReceiveFromClientDataEvent(string data, string ip, DateTime time)
        {
            this.Invoke(new Action(() =>
            {
                ToClientRevMsg.AppendText(string.Format("   {0}/{1} {2}\n", DateTime.Now.ToString("yyyy-dd-MM HH:mm:ss"),
                              ip, data.Replace("\0", "")));
            }));
        }

        /// <summary>
        /// 接收来自服务器的信息事件
        /// </summary>
        private void ReceiveFromSeverDataEvent(ModelTcpConnectServer tcpConnectSever, string data)
        {
            this.Invoke(new Action(() =>
            {
                ToSeverRevMsg.AppendText(string.Format("   {0}/{1}/{2} {3}\n", DateTime.Now.ToString("yyyy-dd-MM HH:mm:ss"),
                              tcpConnectSever.Ip, tcpConnectSever.Dst, data.Replace("\0", "")));
            }));

        }

        private void HelpBtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("版本号V1.1");
        }

        private void 加载文件ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //实例化文件读取窗体
            OpenFileDialog openFile = new OpenFileDialog();
            //设置选中类型
            openFile.Filter = "Config Files(*.JSON)|*.JSON|All File(*.*)|*.*";
            //读取DXF文件
            openFile.Title = "读取配置文件";

            if (DialogResult.OK == openFile.ShowDialog())
            {
                IConfig<ModelConfig> config = new JsonConfig<ModelConfig>();
                //根据选择的目录读取配置文件
                var curConfig = config.ReadConfig(openFile.FileName);
                //将读取到的配置文件，保存到应用程序的数据目录下，以便在其他地方或下次启动时能够方便地访问和使用。
                //路径标准化：通过在读取后保存，可以确保配置文件保存在统一的路径下，便于管理和维护。
                config.SaveConfig(curConfig, _userGetConfig.GetPath());
            }
            InitCofig();
            ShowSeversDgv();
            ShowClientDgv();
        }

        private void 另存文件ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //保存文件实例
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            //配置保存文件
            saveFileDialog.Filter = "变量(*.JSON)|*.JSON|所有文件|*.*";//设置文件类型
            saveFileDialog.FileName = "导出";//设置默认文件名
            saveFileDialog.DefaultExt = "JSON";//设置默认格式（可以不设）
            saveFileDialog.AddExtension = true;//设置自动在文件名中添加扩展名

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileControl file = new FileControl();
                file.CreateFile(saveFileDialog.FileName);

                IConfig<ModelConfig> config = new JsonConfig<ModelConfig>();
                var curConfig = config.ReadConfig(_userGetConfig.GetPath());
                config.SaveConfig(curConfig, saveFileDialog.FileName);
            }
        }


        private void TcpipControl_VisibleChanged(object sender, EventArgs e)
        {

        }

        private void TcpipControl_Enter(object sender, EventArgs e)
        {

        }
    }
}
