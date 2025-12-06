using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PurviewManagement
{
    /// <summary>
    /// 当前权限配置路径
    /// </summary>
    public class ModelPath
    {
        private static ModelPath _instance;

        private ModelPath()
        {
        }

        public static ModelPath GetInstance()
        {
            if (_instance == null)
            {
                _instance = new ModelPath();
            }
            return _instance;
        }

        /// <summary>
        /// 权限配置路径
        /// </summary>
        public string PurViewConfigPath { get; set; } = "";

    }
}
