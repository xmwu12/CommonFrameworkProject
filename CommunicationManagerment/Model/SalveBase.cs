using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    /// <summary>
    /// 从站基类
    /// </summary>
    public class SalveBase
    {
        /// <summary>
        /// 从站标识符
        /// </summary>
        public Guid Key { get; set; }

        /// <summary>
        /// 从站名称
        /// </summary>
        public string Name { get; set; } = "";

        /// <summary>
        /// 从站连接状态
        /// </summary>
        private int _status = 0;

        public int ConnectStatus
        {
            get { return _status; }
            set { _status = value; }
        }


    }
}
