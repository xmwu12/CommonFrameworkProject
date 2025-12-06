using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    /// <summary>
    /// 读写模式
    /// </summary>
    public enum EmMode
    {
        CircleRead, //循环读
        ReadAndWrite  //读写
    }

    /// <summary>
    /// 变量类型
    /// </summary>
    public enum EmValType
    {
        Bool, Int16, Int32, Double, String, Byte
    }

    public class ValBase
    {
        /// <summary>
        /// 主键
        /// </summary>
        public Guid Key { get; set; }
        /// <summary>
        /// 从站键
        /// </summary>
        public Guid SalveKey { get; set; }
        /// <summary>
        /// 序号索引
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 功能模式
        /// </summary>
        public EmMode Mode { get; set; }
        /// <summary>
        /// 循环时间
        /// </summary>
        public int CircleTime { get; set; }
        /// <summary>
        /// 变量类型
        /// </summary>
        public EmValType ValType { get; set; }
        /// <summary>
        /// 是否连接
        /// </summary>
        public bool IsConnect { get; set; } = false;
        /// <summary>
        /// 发送次数
        /// </summary>
        public int SendCount { get; set; }

    }
}
