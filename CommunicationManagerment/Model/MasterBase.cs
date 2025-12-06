using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    /// <summary>
    /// 主站基类
    /// </summary>
    public class MasterBase
    {
        /// <summary>
        /// 主站标识符
        /// </summary>
        public Guid  Key { get; set; }

        /// <summary>
        /// 主站名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 连接状态
        /// </summary>
        public bool IsConnect { get; set; }
    }
}
