using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TipsFrm
{
    /// <summary>
    /// 由显示层使用（Show()、SeachShow()）
    /// 用于 UI 展示和筛选
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class CreateTrigger<T> : CreateBase where T : ModelTriggerInfo
    {
       
        private List<T> _curModels = new List<T>();// 成员变量，存储当前数据。这种设计是典型的 "数据缓存" 或 "状态保持" 模式：
        /// <summary>
        /// 当前实体类集合
        /// 实例属性，用于显示处理
        /// </summary>
        public List<T> CurModels
        {
            get { return _curModels; }
            set { _curModels = value; }
        }

        public IShow<T, DataGridView> ShowView { get; set; }

        public IConfigSave<T> SaveConfig { get; set; }

        public CreateTrigger(IShow<T, DataGridView> show,
                            IConfigSave<T> saveConfig)
        {
            ShowView = show;
            SaveConfig = saveConfig;
            //CurRefresh = curRefresh;
        }

        /// <summary>
        /// 根据筛选内容，等级，模式，完成情况，分页，显示
        /// </summary>
        /// <param name="select">筛选内容</param>
        /// <param name="levelStatue">1:轻度 2:一般 3:重度</param>
        /// <param name="infoStatue">1:信息 2:报警</param>
        /// <param name="finStatue">1.已完成 2.未完成</param>
        /// <param name="curPage">页</param>
        /// <param name="dgv">容器</param>
        /// <returns></returns>
        public ModelResult<int> SeachShow(string select, Tuple<bool, bool, bool> levelStatue, Tuple<bool, bool> infoStatue, Tuple<bool, bool> finStatue, int curPage, DataGridView dgv)
        {
            List<T> models = new List<T>();

            //对数据进行克隆
            for (int i = 0; i < _curModels.Count; i++)
            {
                models.Add(_curModels[i].Clone<T>());
            }

            //执行完成筛选
            if (finStatue.Item1 && !finStatue.Item2)
            {
                models = _curModels.FindAll(s => !s.IsFin);
            }
            else if (finStatue.Item2 && !finStatue.Item1)
            {
                models = _curModels.FindAll(s => s.IsFin);
            }

            //执行信息还是报警筛选
            if (infoStatue.Item1 && !infoStatue.Item2)
            {
                models = _curModels.FindAll(s => s.Level == EmLevel.None);
            }
            else if (infoStatue.Item2 && !infoStatue.Item1)
            {
                models = _curModels.FindAll(s => s.Level != EmLevel.None);
            }

            //执行轻度到重度筛选
            List<T> seModels = new List<T>();
            //如果传入的是信息的话，在集合末尾依次添加查询到models的属性EmLevel为None的元素
            if (infoStatue.Item1) seModels.AddRange(models.FindAll(s => s.Level == EmLevel.None));
            //如果传入的是等级的话，在集合末尾依次添加查询到models的属性Level所对应的等级元素
            if (levelStatue.Item1) seModels.AddRange(models.FindAll(s => s.Level == EmLevel.Low));
            if (levelStatue.Item2) seModels.AddRange(models.FindAll(s => s.Level == EmLevel.Normal));
            if (levelStatue.Item3) seModels.AddRange(models.FindAll(s => s.Level == EmLevel.High));

            models = seModels;

            ShowView.Config();
            return ShowView.Show(select, curPage, dgv, models);
        }

        /// <summary>
        /// 筛选显示
        /// </summary>
        /// <param name="select">筛选内容</param>
        /// <param name="curPage">页</param>
        /// <param name="dgv">容器</param>
        /// <returns></returns>
        public virtual ModelResult<int> Show(string select, int curPage, DataGridView dgv)
        {
            ShowView.Config();
            return ShowView.Show(select, curPage, dgv, _curModels);
        }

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

                //这边判断是用于让用户选择保存文件的位置和文件名。
                if (saveFile.ShowDialog() == DialogResult.OK)//页面弹出判断是否点击确定按钮
                {
                    // IUserConfigFunc<T> userFunc = new UserConfigFunc<T>();
                    //var result = userFunc.SaveInfoConfigByCsv(ts, saveFile.FileName);
                }
            });

            var curResult = SaveConfig.Save(delegateSave, _curModels);
            ModelResult modelResult = curResult;
            return modelResult;
        }
    }
}
