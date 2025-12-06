using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogCtrl
{
    public class ModelLog
    {
        /// <summary>
        /// 发生事件
        /// </summary>
        public DateTime Time { get; set; }
        /// <summary>
        /// 日志状态
        /// </summary>
        public EmStatue Statue { get; set; }
        /// <summary>
        /// 日志信息
        /// </summary>
        public string Msg { get; set; }
    }
}
