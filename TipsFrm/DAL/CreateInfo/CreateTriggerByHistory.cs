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
    /// 获取其他地方的历史数据
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public delegate List<T> DelegateGetHistoryInfos<T>();

    public class CreateTriggerByHistory<T> : CreateTrigger<T> where T : ModelTriggerInfo
    {
        public CreateTriggerByHistory(IShow<T, DataGridView> show,
                            IConfigSave<T> saveConfig) : base(show, saveConfig)
        {
            ShowView = show;
            SaveConfig = saveConfig;
        }

        /// <summary>
        /// 筛选显示
        /// </summary>
        /// <param name="select">筛选内容</param>
        /// <param name="levelStatue">1:轻度 2:一般 3:重度</param>
        /// <param name="infoStatue">1:信息 2:报警</param>
        /// <param name="finStatue">1.已完成 2.未完成</param>
        /// <param name="curPage"></param>
        /// <param name="dgv"></param>
        /// <returns></returns>
        public ModelResult<int> SeachShow(string select, DateTime sTime, DateTime eTime, Tuple<bool, bool, bool> levelStatue, Tuple<bool, bool> infoStatue, Tuple<bool, bool> finStatue, int curPage, DataGridView dgv)
        {
            List<T> models = new List<T>();
            for (int i = 0; i < CurModels.Count; i++)
            {
                models.Add(CurModels[i].Clone<T>());//深拷贝
            }

            //时间筛选
            if (sTime > eTime) return new ModelResult<int> { isFin = true, isErr = true, ErrMsg = "开始时间比结束时间大", GetT = 0 };
            models = models.FindAll(s => s.CreateTime >= sTime && s.CreateTime <= eTime);

            //完成筛选
            if (finStatue.Item1 && !finStatue.Item2)
            {
                models = CurModels.FindAll(s => !s.IsFin);
            }
            else if (finStatue.Item2 && !finStatue.Item1)
            {
                models = CurModels.FindAll(s => s.IsFin);
            }

            //信息筛选
            if (infoStatue.Item1 && !infoStatue.Item2)
            {
                models = CurModels.FindAll(s => s.Level == EmLevel.None);
            }
            else if (infoStatue.Item2 && !infoStatue.Item1)
            {
                models = CurModels.FindAll(s => s.Level != EmLevel.None);
            }

            //等级筛选
            List<T> seModels = new List<T>();
            if (infoStatue.Item1)
            {
                seModels.AddRange(models.FindAll(s => s.Level == EmLevel.None));
            }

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
        /// <param name="levelStatue">1:轻度 2:一般 3:重度</param>
        /// <param name="infoStatue">1:信息 2:报警</param>
        /// <param name="finStatue">1.已完成 2.未完成</param>
        /// <param name="curPage"></param>
        /// <param name="dgv"></param>
        /// <returns></returns>
        public ModelResult<int> SeachShow(string select, DateTime sTime, DateTime eTime, Tuple<bool, bool, bool> levelStatue, Tuple<bool, bool> infoStatue, Tuple<bool, bool> finStatue, int curPage, DataGridView dgv, DelegateGetHistoryInfos<T> getHistoryInfos)
        {
            List<T> models = new List<T>();
            for (int i = 0; i < CurModels.Count; i++)
            {
                models.Add(CurModels[i].Clone<T>());//深拷贝
            }

            if (getHistoryInfos != null)
            {
                for (int i = 0; i < getHistoryInfos().Count; i++)
                {
                    models.Add(getHistoryInfos()[i].Clone<T>());//深拷贝
                }
            }

            //时间筛选
            if (sTime > eTime) return new ModelResult<int>() { isErr = true, isFin = true, GetT = 0, ErrMsg = "开始时间比结束时间大!" };
            models = models.FindAll(s => s.CreateTime >= sTime && s.CreateTime <= eTime);



            //完成筛选
            if (finStatue.Item1 && !finStatue.Item2)
            {
                models = CurModels.FindAll(s => s.IsFin);
            }
            else if (finStatue.Item2 && !finStatue.Item1)
            {
                models = CurModels.FindAll(s => !s.IsFin);
            }


            //信息筛选
            if (infoStatue.Item1 && !infoStatue.Item2)
            {
                models = CurModels.FindAll(s => s.Level == EmLevel.None);
            }
            else if (infoStatue.Item2 && !infoStatue.Item1)
            {
                models = CurModels.FindAll(s => s.Level != EmLevel.None);
            }


            //等级筛选
            List<T> seModels = new List<T>();
            if (infoStatue.Item1)
            {
                seModels.AddRange(models.FindAll(s => s.Level == EmLevel.None));
            }

            if (levelStatue.Item1) seModels.AddRange(models.FindAll(s => s.Level == EmLevel.Low));
            if (levelStatue.Item2) seModels.AddRange(models.FindAll(s => s.Level == EmLevel.Normal));
            if (levelStatue.Item3) seModels.AddRange(models.FindAll(s => s.Level == EmLevel.High));

            models = seModels;


            #region 去重处理

            #endregion

            ShowView.Config();
            return ShowView.Show(select, curPage, dgv, models);
        }

        /// <summary>
        /// 显示
        /// </summary>
        /// <param name="select">筛选内容</param>
        /// <param name="curPage"></param>
        /// <param name="dgv"></param>
        /// <returns></returns>
        public override ModelResult<int> Show(string select, int curPage, DataGridView dgv)
        {

            ShowView.Config();
            return ShowView.Show(select, curPage, dgv, CurModels);
        }

        /// <summary>
        /// 显示
        /// </summary>
        /// <param name="select">筛选内容</param>
        /// <param name="curPage"></param>
        /// <param name="dgv"></param>
        /// <returns></returns>
        public ModelResult<int> Show(string select, int curPage, DataGridView dgv, DelegateGetHistoryInfos<T> getHistoryInfos)
        {
            List<T> models = new List<T>();
            for (int i = 0; i < CurModels.Count; i++)
            {
                models.Add(CurModels[i].Clone<T>());//深拷贝
            }

            if (getHistoryInfos != null)
            {
                for (int i = 0; i < getHistoryInfos().Count; i++)
                {
                    models.Add(getHistoryInfos()[i].Clone<T>());//深拷贝
                }
            }

            #region 去重处理

            #endregion

            ShowView.Config();
            return ShowView.Show(select, curPage, dgv, models);
        }
    }
}

