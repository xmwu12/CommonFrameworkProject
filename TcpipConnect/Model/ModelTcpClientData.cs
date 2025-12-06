using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public class ModelTcpClientData
    {
        byte[] _buffer = new byte[2028];
        /// <summary>
        /// 缓冲区
        /// </summary>
        public byte[] Buffer
        {
            get { return _buffer; }
            set { _buffer = value; }
        }

        /// <summary>
        /// 客户端主键
        /// </summary>
        public Guid KeyToClient { get; set; }

    }
}
