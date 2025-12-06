using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PurviewManagement
{
    /// <summary>
    /// 当前权限实体类
    /// </summary>
    public class ModelPurView
    {
        /// <summary>
        /// 句柄
        /// </summary>
        public string Handle { get; set; }

        /// <summary>
        /// 是否使用
        /// </summary>
        public bool IsUse { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserPassword { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public bool[] PType { get; set; } = new bool[11];
    }
}
