using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PathMangerment
{
    /// <summary>
    /// 路径类
    /// </summary>
    public class ModelPath
    {
        /// <summary>
        /// 路径名称
        /// </summary>
        public string Name { get; set; } = "";

        /// <summary>
        /// 路径地址
        /// </summary>
        public string Path { get; set; } = "";

        /// <summary>
        /// 路径令牌
        /// </summary>
        public string Token { get; set; } = "";
    }

    /// <summary>
    /// 数据库路径
    /// </summary>
    public class ModelDbPath : ModelPath
    {
        /// <summary>
        /// 数据库的名称
        /// </summary>
        public string DataBaseName { get; set; }

        /// <summary>
        /// 数据库密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 数据库表名
        /// </summary>
        public string Table { get; set; }

    }
}
