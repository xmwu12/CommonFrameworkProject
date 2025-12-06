using LogCtrl.BLL.Interface;
using LogCtrl.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogCtrl.BLL.Implementations
{
    public class Log4NetReadLog : IReadLog
    {
        public DataTable ReadToTime(DateTime startTime, DateTime endTime, string path)
        {
            DataTable readDt = new DataTable();//实例化datatable表

            ReadSystemLog readSystemLog = new ReadSystemLog(); //引用DAL层的读取系统日志类

            try
            {
                readSystemLog.ReadSystemLogFunc(startTime, endTime, path, out readDt);
            }
            catch (Exception ex)
            {
                throw new Exception("读取失败\n" + ex.ToString());
            }
            return readDt;
        }
    }
}
