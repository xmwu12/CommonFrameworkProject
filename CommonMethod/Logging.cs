using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonMethod
{
    public class Logging
    {
        #region 私有字段
        private string filePath;//声明日志文件路径
        private FileControl fileControl = new FileControl();//声明文件控制类
        #endregion

        #region 构造函数
        public Logging(string path)
        {
            if (!fileControl.existFileInfo(path))  //判断日志文件是否存在，不存在则创建
            {
                fileControl.CreateFile(path); //创建文件方法
                this.filePath = path; //将日志文件路径赋值给私有字段
            }
        }
        #endregion


        #region 公共方法
        /// <summary>
        /// 写入日志
        /// </summary>
        /// <param name="log">日志内容</param>
        /// <param name="type">日志类型</param>
        public void WriteLog(string log, string type)
        {
            string Time = DateTime.Now.ToString(); //获取当前时间
            string Type = type; //日志类型
            string Info = log; //日志信息

            System.IO.StreamWriter writer = null; //声明流写入器
            try
            {
                string pathFile = filePath + string.Format("\\{0}.txt", DateTime.Now.ToString("yyyy-MM-dd"));
                writer = !System.IO.File.Exists(pathFile) ? System.IO.File.CreateText(pathFile) : System.IO.File.AppendText(pathFile); //判断文件是否存在，如果不存在则创建，存在则添加
                writer.WriteLine(string.Format("Logging{0},{1},{2}", Time, Type, Info));    //写入日志信息
            }
            catch (Exception)
            {
                if (writer != null)
                {
                    writer.Close();  //如果出现异常，关闭流写入器
                }
            }
        }

        /// <summary>
        /// 读取范围内的日志文件（开始时间，结束时间）
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public DataTable ReadLogData(DateTime startTime, DateTime endTime)
        {
            DataTable loggingData = new DataTable(); //定义日志数据表
            loggingData.Columns.Add("事件", Type.GetType("System.DateTime"));
            loggingData.Columns.Add("级别");
            loggingData.Columns.Add("信息");

            List<FileControl.ProgramFile> fileList = fileControl.ReadAllFileMessage(filePath);

            foreach (FileControl.ProgramFile file in fileList)
            {
                DateTime fileDateTime = Convert.ToDateTime(file.fileName); //定义临时时间，将文件名转换为时间
                if (fileDateTime.Date >= startTime.Date && fileDateTime.Date <= endTime.Date)
                {
                    string[] allLine = fileControl.ReadAllLinesFile(filePath + "\\" + file.fileName + ".txt", Encoding.UTF8); //定义一个数组，读取文件所有行
                    List<string> arangeLine = new List<string>(); //定义临时列表集合，将文件内容按行存入列表
                    foreach (string line in allLine)
                    {
                        //这段代码的主要目的是通过检查每一行是否包含“|”分隔符来判断日志内容是否为多行。如果是多行日志，
                        //它会将后续行追加到前面行的末尾，以确保多行日志被正确地组合在一起。
                        if (line.Contains("|"))
                        {
                            arangeLine.Add(line); //如果包含这个分隔符，则认为这一行是一个独立的日志记录。则将该行内容添加到列表中
                        }
                        if (!line.Contains("|"))
                        {
                            arangeLine[arangeLine.Count - 1] += line; //如果当前行不包含“|”符号，则认为这一行是上一行日志记录的一部分，因此需要将其追加到arangeLine列表中的最后一行。
                        }
                    }
                    foreach (string lineText in arangeLine)
                    {
                        if (lineText.Trim() != "")
                        {
                            string[] split = lineText.Split('|');//通过“|”符号分割日志内容
                            DataRow dr = loggingData.NewRow();
                            dr["时间"] = split[1];
                            dr["级别"] = split[2];
                            dr["信息"] = split[3];
                            loggingData.Rows.Add(dr);
                        }
                    }

                }
            }
            return loggingData;
        }
        #endregion 

    }
}
