using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogCtrl.BLL.Interface
{
    public  interface IReadLog
    {
        /// <summary>
        /// 接口：读取时间范围内的日志文件
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        DataTable ReadToTime(DateTime startTime, DateTime endTime, string path);
    }
}
