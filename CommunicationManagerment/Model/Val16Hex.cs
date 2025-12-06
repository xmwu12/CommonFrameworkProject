using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    public class Val16Hex:ValBase 
    {
        /// <summary>
        /// 变量地址
        /// </summary>
        public int Adress { get; set; }
        /// <summary>
        /// 变量长度
        /// </summary>
        public int Length { get; set; }

        /// <summary>
        /// 写入变量值
        /// </summary>
        public List<object> WriteValue { get; set; } = new List<object>();

        /// <summary>
        /// 读取变量值
        /// </summary>
        public List<object> ReadValue { get; set; } = new List<object>();
    }
}
