using CommonMethod;
using Config;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TipsFrm
{
    public class SaveConfig<T> where T : class
    {
        /// <summary>
        /// JSON保存配置
        /// </summary>
        /// <param name="t">泛型对象集合</param>
        /// <param name="path">文件路径</param>
        /// <returns></returns>
        public ModelResult SaveByJson(List<T> t, string path)
        {
            FileControl file = new FileControl();//实例化文件控制类
            try
            {
                if (!file.existFileInfo(path))
                {
                    file.CreateFile(path);//创建文件
                }

                IConfig<T> config = new JsonConfig<T>();//实例化实体类配置类
                config.SaveConfigs(t, path);

                return new ModelResult() { isErr = false, isFin = true, ErrMsg = "" };
            }
            catch (Exception ex)
            {
                return new ModelResult() { isErr = true, isFin = true, ErrMsg = ex.Message };
            }
        }

        /// <summary>
        /// CSV保存配置
        /// </summary>
        /// <param name="t">泛型对象集合</param>
        /// <param name="path">文件路径</param>
        /// <returns></returns>
        public ModelResult SaveByCsv(List<T> t, string path)
        {
            DataTable dt = new DataTable();
            FileControl file = new FileControl();//实例化文件控制类
            try
            {
                if (!file.existFileInfo(path))
                {
                    file.CreateFile(path);//创建文件
                }

                T newT = Activator.CreateInstance<T>();//实例化T
                var ps = newT.GetType().GetProperties();//反射获取全部公共属性

                for (int i = 0; i < ps.Length; i++)
                {
                    dt.Columns.Add(ps[i].Name);
                }

                for (int i = 0; i < t.Count; i++)
                {
                    DataRow dr = dt.NewRow();//创建新的行

                    for (int j = 0; j < newT.GetType().GetProperties().Length; j++)
                    {
                        dr[j] = t[i].GetType().GetProperties()[j].GetValue(t[i]);//反射获取值

                        if (t[i].GetType().GetProperties()[j].Name == "Level")
                        {
                            switch ((EmLevel)t[i].GetType().GetProperties()[j].GetValue(t[i]))
                            {
                                case EmLevel.Low: dr[j] = "轻度"; break;
                                case EmLevel.Normal: dr[j] = "一般"; break;
                                case EmLevel.High: dr[j] = "重度"; break;

                            }
                        }
                    }
                    dt.Rows.Add(dr);
                }

                CsvReadAndSaveBase csvReadAndSave = new CsvReadAndSaveBase();
                csvReadAndSave.Save(dt, path);//CSV保存

                return new ModelResult() { isFin = true };
            }
            catch (Exception ex)
            {
                return new ModelResult() { isErr = true, isFin = true, ErrMsg = ex.Message };
            }
        }
    }
}
