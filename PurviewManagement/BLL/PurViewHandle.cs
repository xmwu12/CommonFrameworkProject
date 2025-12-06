using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PurviewManagement
{
    /// <summary>
    /// 权限处理类
    /// </summary>
    public class PurViewHandle
    {
        private static PurViewHandle _instance;

        private PurViewHandle()
        {
        }

        public static PurViewHandle GetInstance()
        {
            if (_instance == null)
            {
                _instance = new PurViewHandle();
            }
            return _instance;
        }

        /// <summary>
        /// 权限设定
        /// </summary>
        /// <returns></returns>
        public bool Set(EmPurLevel level)
        {
            //判断是否登录中
            if (!ModelLogin.GetInstance().IsLogin)
            {
                SysInfoAcquistion.GetInstance().WriteInfo(0, "请先登录");
                return false;
            }

            //获取全部用户
            var models = PurviewConfig.GetInstance().Read(ModelPath.GetInstance().PurViewConfigPath);
            //获取当前用户
            var model = models.Find(s => s.UserName == ModelLogin.GetInstance().Name.Trim());
            //用户等级
            var userLevel = LevelChange(model.PType);

            if (userLevel >= (int)level)
            {
                return true;
            }
            else
            {
                SysInfoAcquistion.GetInstance().WriteInfo(0, "当前没有权限");
                return false;
            }


        }

        /// <summary>
        /// 权限等级获取
        /// </summary>
        /// <param name="types"></param>
        /// <returns></returns>
        public int LevelChange(bool[] types)
        {
            int level = 0;

            //循环遍历types数组，如果有true，则获取其索引值作为权限等级
            for (int i = types.Length - 1; i >= 0; i--)
            {
                if (types[i])
                {
                    level = i;
                    break;
                }
            }
            return level;
        }

    }
}
