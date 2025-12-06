using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Config;
using CommonMethod;

namespace TcpipConnect
{
    public partial class ViewSeversEdit : Form
    {
        /// <summary>
        /// 是否修改
        /// </summary>
        private bool _isModify = false;

        /// <summary>
        /// 配置文件路径
        /// </summary>
        private string _path;

        /// <summary>
        /// 创建服务器实体类对象
        /// </summary>
        private ModelTcpConnectServer _modelTcpConnect = new ModelTcpConnectServer();

        /// <summary>
        /// 创建服务器新增实体类对象刷新视图委托
        /// </summary>
        public delegate void DelegateRefreshView();

        /// <summary>
        /// 实例化服务器新增实体类刷新视图委托刷新视图委托对象
        /// </summary>
        public DelegateRefreshView RefreshView;


        /// <summary>
        /// 修改模式
        /// </summary>
        /// <param name="modelTcpConnect"></param>
        public ViewSeversEdit(ModelTcpConnectServer modelTcpConnect, string path)
        {
            InitializeComponent();
            _modelTcpConnect = modelTcpConnect;
            _path = path;

            NameTx.Text = _modelTcpConnect.SeverName;
            IpTx.Text = modelTcpConnect.Ip;
            DstTx.Text = modelTcpConnect.Dst.ToString();
            IsConnect.Text = modelTcpConnect.IsConnect ? "否" : "是";
            this.Text = "修改模式";
            _isModify = true;

        }

        /// <summary>
        /// 新增模式
        /// </summary>
        /// <param name="modelTcpConnect"></param>
        public ViewSeversEdit(string path)
        {
            InitializeComponent();

            _path = path;
            IsConnect.Text = "否";
            this.Text = "新增模式";
            _isModify = false;
        }

        private void ViewSeversEdit_Load(object sender, EventArgs e)
        {

        }

        private void OkBtn_Click(object sender, EventArgs e)
        {
            if (NameTx.Text == null) { MessageBox.Show("当前服务器名称不能为空"); return; }

            var isExist = int.TryParse(DstTx.Text, out var result);
            if (!isExist) { MessageBox.Show("当前端口号需要为数字"); return; }

            string[] nums = IpTx.Text.Split('.');
            if (nums.Length != 4) { MessageBox.Show("当前IP不正确"); return; }

            //修改模式
            if (_isModify)
            {
                //将修改后的信息写入对象
                _modelTcpConnect.SeverName = NameTx.Text;
                _modelTcpConnect.Ip = IpTx.Text;
                _modelTcpConnect.Dst = int.Parse(DstTx.Text);
                _modelTcpConnect.IsConnect = IsConnect.SelectedIndex == 0 ? false : true;

                //判断路径中是否存在配置文件，如果不存在则创建
                FileControl fileControl = new FileControl();
                if (!fileControl.existFileInfo(_path)) fileControl.CreateFile(_path);

                //通过接口实例化实体类的JsonConfig类
                IConfig<ModelConfig> config = new JsonConfig<ModelConfig>();
                //读取配置文件
                var curConfig = config.ReadConfig(_path);
                //如果配置文件不存在则创建，存在则引用
                curConfig = curConfig == null ? new ModelConfig() : curConfig;
                //查找服务器实体类集合中主键于当前实体类主键相同的对象的索引
                var index = curConfig.Servers.FindIndex(s => s.MainKey == _modelTcpConnect.MainKey);
                //将当前服务器实体类对象赋值给配置文件中服务器实体类集合中找到的对应索引的对象
                curConfig.Servers[index] = _modelTcpConnect;
                //当前服务器实体类对象保存到配置文件中
                config.SaveConfig(curConfig, _path);
            }
            else //新增模式
            {
                //将输入框内的信息写入对象
                _modelTcpConnect.MainKey = new Guid();
                _modelTcpConnect.SeverName = NameTx.Text;
                _modelTcpConnect.Ip = IpTx.Text;
                _modelTcpConnect.Dst = int.Parse(DstTx.Text);
                _modelTcpConnect.IsConnect = IsConnect.SelectedIndex == 0 ? false : true;

                //判断路径中是否存在配置文件，如果不存在则创建
                FileControl fileControl = new FileControl();
                if (!fileControl.existFileInfo(_path)) fileControl.CreateFile(_path);
                //通过接口实例化实体类的JsonConfig类
                IConfig<ModelConfig> config = new JsonConfig<ModelConfig>();
                //读取配置文件
                var curConfig = config.ReadConfig(_path);
                //如果配置文件不存在则创建，存在则引用
                curConfig = curConfig == null ? new ModelConfig() : curConfig;
                //在读取到的配置文件中新增当前对象信息
                curConfig.Servers.Add(_modelTcpConnect);
                //当前服务器实体类对象保存到配置文件中
                config.SaveConfig(curConfig, _path);
            }
            if (RefreshView != null)
            {
                RefreshView();
            }
            this.Close();
        }
    }
}
