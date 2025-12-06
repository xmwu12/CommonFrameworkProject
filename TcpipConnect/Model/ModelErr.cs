using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public class ModelErr
    {
        /// <summary>
        /// 错误信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 错误ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 是否错误
        /// </summary>
        public bool isErr { get; set; }
    }
}
