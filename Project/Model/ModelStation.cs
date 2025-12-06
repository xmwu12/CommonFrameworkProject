using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    /// <summary>
    /// 工站类
    /// </summary>
    public class ModelStation
    {
        /// <summary>
        /// 工站主键
        /// </summary>
        public Guid  Key { get; set; }

        /// <summary>
        /// 工站索引
        /// </summary>
        public int StationIndex { get; set; }

        /// <summary>
        /// 设备Key
        /// </summary>
        public string Mechine { get; set; }

        /// <summary>
        /// 工站名称
        /// </summary>
        public string StationName { get; set; }

        /// <summary>
        /// 工站规格
        /// </summary>
        public string Model { get; set; }

        /// <summary>
        /// 工站使能
        /// </summary>
        public bool IsDidable { get; set; }
    }
}
