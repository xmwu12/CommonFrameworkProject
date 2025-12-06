using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonMethod;

namespace TipsFrm
{
    /// <summary>
    /// CSV读取存储
    /// </summary>
    public class CsvReadAndSaveBase
    {
        /// <summary>
        /// 变量保存
        /// </summary>
        /// <param name="listVal"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public virtual void Save(DataTable dt, string path)
        {
            try
            {
                //实例化CSV功能
                CsvFunc csvFunc = new CsvFunc();
                //dt转换为CSV
                string csvText = csvFunc.DataTableToCsv(dt);
                //将CSV全部写入到对应路径
                FileControl file = new FileControl();
                string[] linses = csvText.Replace("\r\n", "&").Split('&');

                if (!file.existFileInfo(path))
                    file.CreateFile(path);

                file.FileAllWrite(linses, path, Encoding.Default);

            }
            catch (Exception ex)
            {
                throw new Exception("变量保存失败!\n" + ex.ToString());
            }
        }

        /// <summary>
        /// 变量读取
        /// </summary>
        /// <param name="listVal"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public virtual DataTable Read(string path)
        {
            try
            {

                //读取文件全部内容
                FileControl file = new FileControl();
                string[] linses = file.ReadAllLinesFile(path, Encoding.Default);
                //实例化CSV功能
                CsvFunc csvFunc = new CsvFunc();
                //Csv转换为dt
                DataTable dt = csvFunc.CsvToDataTable(linses);

                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("读取失败!\n" + ex.ToString());
            }
        }
    }
}
