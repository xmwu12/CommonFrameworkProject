using CommonMethod;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogCtrl.DAL
{
    public class ReadSystemLog
    {
        /// <summary>
        /// 读取范围时间内的系统日志
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="path">日志路径</param>
        /// <param name="readDt">返回内存数据表</param>
        public void ReadSystemLogFunc(DateTime startTime, DateTime endTime, string path, out DataTable readDt)
        {
            Logging log = new Logging(path);
            readDt = log.ReadLogData(startTime, endTime);
        }
    }
}
