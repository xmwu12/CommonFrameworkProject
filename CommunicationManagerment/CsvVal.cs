using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    /// <summary>
    /// Csv保存类
    /// </summary>
    public class CsvVal
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 功能模式
        /// </summary>
        public string Mode { get; set; }
        /// <summary>
        /// 循环时间
        /// </summary>
        public int CircleTime { get; set; }
        /// <summary>
        /// 变量类型
        /// </summary>
        public string ValType { get; set; }
        /// <summary>
        /// 地址
        /// </summary>
        public int Adress { get; set; }
        /// <summary>
        /// 长度
        /// </summary>
        public int Length { get; set; }
        /// <summary>
        /// 站号
        /// </summary>
        public int Station { get; set; }
    }
}
