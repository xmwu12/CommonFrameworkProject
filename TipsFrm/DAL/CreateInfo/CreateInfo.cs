using Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TipsFrm
{
    public class CreateInfo<T> : CreateBase where T : ModelInfo
    {
        /// <summary>
        /// 当前实体类集合
        /// </summary>
        private List<T> _curModels = new List<T>();// 成员变量，存储当前数据。这种设计是典型的 "数据缓存" 或 "状态保持" 模式：
        public List<T> CurModels
        {
            get { return _curModels; }
            set { _curModels = value; }
        }

        /// <summary>
        /// 定义IShow接口属性
        /// </summary>
        public IShow<T, DataGridView> ShowView { get; set; }

        /// <summary>
        /// 定义IConfigRead接口属性
        /// </summary>
        public IConfigRead<T> ReadConfig { get; set; }

        /// <summary>
        /// ding定义IConfigSave接口属性
        /// </summary>
        public IConfigSave<T> SaveConfig { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="show"></param>
        /// <param name="readConfig"></param>
        /// <param name="saveConfig"></param>
        public CreateInfo(IShow<T, DataGridView> show, IConfigRead<T> readConfig, IConfigSave<T> saveConfig)
        {
            ShowView = show;
            ReadConfig = readConfig;
            SaveConfig = saveConfig;
        }

        /// <summary>
        /// 显示数据的方法
        /// </summary>
        /// <param name="select">查询条件</param>
        /// <param name="curPage">当前页码</param>
        /// <param name="dgv">数据表格控件</param>
        /// <returns>包含整数结果的ModelResult对象</returns>
        public ModelResult<int> Show(string select, int curPage, DataGridView dgv)
        {
            ShowView.Config();
            return ShowView.Show(select, curPage, dgv, _curModels);
        }

        /// <summary>
        /// 读取Json配置文件
        /// </summary>
        /// <param name="path"></param>
        /// <returns>委托执行 → ReadInfoConfigByCsv() → ReadByCsv() → ModelResults<T> → result.GetTs → List<T></returns>
        public virtual ModelResult ReadConfigByJson(string path)
        {
            DelegateReadFunc<T> delegateRead = new DelegateReadFunc<T>(() =>
            {
                IUserConfigFunc<T> userFunc = new UserConfigFunc<T>();
                var result = userFunc.ReadInfoConfigByJson(path);
                return result.GetTs;
            });

            var curResult = ReadConfig.Read(delegateRead);

            //类型匹配: curResult 的类型是 ModelResult，
            //因此使用 ModelResult modelResult 去接受 curResult 是合理的，因为它们的类型匹配。
            //貌似也可以直接返回curResult，不需要强转一下
            ModelResult modelResult = curResult;
            _curModels = curResult.GetTs;
            return modelResult;
        }

        /// <summary>
        /// 读取Csv配置文件
        /// </summary>
        /// <returns></returns>
        public virtual ModelResult ReadConfigByCsv()
        {
            DelegateReadFunc<T> delegateRead = new DelegateReadFunc<T>(() =>
            {
                List<T> modelInfo = new List<T>(); //创建空列表
                OpenFileDialog openFile = new OpenFileDialog();
                openFile.InitialDirectory = Application.StartupPath;
                openFile.Filter = "所有文件(*.*)|*.*|订单(*.csv)|*.csv";
                openFile.FilterIndex = 2;
                openFile.RestoreDirectory = true;
                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    IUserConfigFunc<T> userFunc = new UserConfigFunc<T>();
                    var result = userFunc.ReadInfoConfigByCsv(openFile.FileName);
                    if (!result.isErr)
                    {
                        modelInfo = result.GetTs;
                    }
                }
                return modelInfo; //即使错误，也会返回空列表，不是NULL，避免空引用异常
            });

            var curReslut = ReadConfig.Read(delegateRead);

            ModelResult modelResult = curReslut;//将泛型结果转换为非泛型基类结果（向上转型）
            _curModels = curReslut.GetTs;  //将读取到的数据集合赋值给成员变量 _curModels 保存，这里是在保存数据到类的内部状态
            return modelResult; //返回操作结果（不包含具体数据）
        }

        /// <summary>
        /// 保存Json配置文件
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public virtual ModelResult SaveConfigByJson(string path)
        {
            DelegateSaveFunc<T> delegateSave = new DelegateSaveFunc<T>((ts) =>
            {
                IUserConfigFunc<T> userFunc = new UserConfigFunc<T>();
                var result = userFunc.SaveInfoConfigByJson(ts, path);
            });
            var curReslut = SaveConfig.Save(delegateSave, _curModels);

            ModelResult modelResult = curReslut;
            return modelResult;
        }

        /// <summary>
        /// 保存Csv配置文件
        /// </summary>
        /// <returns></returns>
        public virtual ModelResult SaveConfigByCsv()
        {
            DelegateSaveFunc<T> delegateSave = new DelegateSaveFunc<T>((ts) =>
            {
                SaveFileDialog saveFile = new SaveFileDialog();
                saveFile.InitialDirectory = Application.StartupPath;//打开初始目录
                saveFile.Title = "选择保存文件";
                saveFile.Filter = "csv files (*.csv)|*.csv|All files (*.*)|*.*|模板(.csv)|*.csv";//过滤条件
                saveFile.FilterIndex = 1;//获取第二个过滤条件开始的文件拓展名
                saveFile.FileName = DateTime.Now.ToString("yyyyMMddHHmmss");//默认保存名称

                if (saveFile.ShowDialog() == DialogResult.OK)//页面弹出判断是否点击确定按钮
                {
                    IUserConfigFunc<T> userFunc = new UserConfigFunc<T>();
                    var result = userFunc.SaveInfoConfigByCsv(ts, saveFile.FileName);
                }
            });
            var curReslut = SaveConfig.Save(delegateSave, _curModels);

            ModelResult modelResult = curReslut;
            return modelResult;
        }



    }
}
