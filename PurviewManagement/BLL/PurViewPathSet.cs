using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PurviewManagement
{
    /// <summary>
    /// 权限路径设置类
    /// </summary>
    public class PurViewPathSet
    {
        public static void Set(string path)
        {
            ModelPath.GetInstance().PurViewConfigPath = path;
        }
    }
}
