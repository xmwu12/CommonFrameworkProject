using CommonMethod;
using Config;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    public class ReadConfig<T> where T : class
    {
        /// <summary>
        /// JSON读取配置
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public ModelResults<T> ReadByJson(string path)
        {
            FileControl file = new FileControl();

            if (!file.existFileInfo(path))//不存在文件跳出
                return new ModelResults<T> { isErr = true, isFin = true, ErrMsg = "不存在文件", GetTs = null };

            IConfig<T> config = new JsonConfig<T>();
            var model = config.ReadConfigs(path);

            return new ModelResults<T> { isErr = false, isFin = true, ErrMsg = "", GetTs = model };
        }
        /// <summary>
        /// CSV读取配置
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public ModelResults<T> ReadByCsv(string path)
        {
            FileControl  file = new FileControl();

            if (!file.existFileInfo(path))//不存在文件跳出
                return new ModelResults<T> { isErr = true, isFin = true, ErrMsg = "不存在文件", GetTs = null };

            CsvReadAndSaveBase csvReadAndSave = new CsvReadAndSaveBase();
            var dt = csvReadAndSave.Read(path);//读取CSV

            List<T> models = new List<T>();//泛型集合

            #region 判断列
            T modelT = Activator.CreateInstance<T>();//实例化T
            int tCount = modelT.GetType().GetProperties().Length;//反射获取集合数量
            if (tCount != dt.Columns.Count) return new ModelResults<T> { isErr = true, isFin = true, ErrMsg = "不能导入此表", GetTs = null }; ;
            #endregion

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                T newT = Activator.CreateInstance<T>();//实例化T
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    object value = dt.Rows[i][j];
                    if (dt.Columns[j].ColumnName == "Level")
                    {
                        switch (value.ToString())
                        {
                            case "轻度": value =EmLevel.Low; break;
                            case "一般": value = EmLevel.Normal; break;
                            case "重度": value = EmLevel.High; break;
                            default: value = EmLevel.Low; break;
                        }
                    }

                    newT.GetType().GetProperty(dt.Columns[j].ColumnName).SetValue(newT, value);
                }
                models.Add(newT);
            }

            return new ModelResults<T> { isErr = false, isFin = true, ErrMsg = "", GetTs = models };
        }
    }
}
