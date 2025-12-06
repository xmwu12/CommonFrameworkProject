using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PurviewManagement
{
    /// <summary>
    /// 权限登录类
    /// </summary>
    public class PurviewLogin
    {
        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="name"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static bool Login(string name, string password)
        {
            //获取全部用户
            var models = PurviewConfig.GetInstance().Read(ModelPath.GetInstance().PurViewConfigPath);
            //遍历判断用户是否存在
            var model = models.Find(s => s.UserName == name.Trim());
            //判断用户是否存在
            if (model == null)
            {
                SysInfoAcquistion.GetInstance().WriteInfo(0, "不存在此用户...");
                return false;
            }
            //密码解密
            var orgPassWord = PurviewConfig.GetInstance().DecryptString(PurviewConfig.GetInstance().Key, model.UserPassword);
            //密码判断
            if (orgPassWord != password.Trim())
            {
                SysInfoAcquistion.GetInstance().WriteInfo(0, "密码不匹配...");
                return false;
            }
            //用户登录
            ModelLogin.GetInstance().IsLogin = true;
            ModelLogin.GetInstance().Name = model.UserName;
            SysInfoAcquistion.GetInstance().WriteInfo(0, "用户登录完成...");
            return true;
        }

        /// <summary>
        /// 用户注销
        /// </summary>
        public static void LoginOff()
        {
            //用户登录
            ModelLogin.GetInstance().IsLogin = false;
            ModelLogin.GetInstance().Name = "";
            SysInfoAcquistion.GetInstance().WriteInfo(0, "用户已注销...");
        }

        /// <summary>
        /// 获取使用中的用户组
        /// </summary>
        /// <returns></returns>
        public static List<string> GetUser()
        {
            //如果权限路径为空，则返回空列表
            if (ModelPath.GetInstance().PurViewConfigPath == "" || ModelPath.GetInstance().PurViewConfigPath == null)
            {
                return new List<string>();
            }

            //获取全部用户
            var models = PurviewConfig.GetInstance().Read(ModelPath.GetInstance().PurViewConfigPath);

            //如果用户信息为空，则返回空列表
            if (models == null)
            {
                models = new List<ModelPurView>();
            }

            List<string> userNames = new List<string>();

            //遍历判断用户是否使用，如果使用则添加到列表中
            foreach (var model in models)
            {
                if (model.IsUse)
                {
                    userNames.Add(model.UserName);
                }
            }
            return userNames;
        }

        /// <summary>
        /// 获取当前用户名称
        /// </summary>
        /// <returns></returns>
        public static string GetCurUserName()
        {
            return ModelLogin.GetInstance().Name;
        }

    }
}
