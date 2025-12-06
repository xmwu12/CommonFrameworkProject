using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PurviewManagement
{
    /// <summary>
    /// 当前登录的用户信息类
    /// </summary>
    public class ModelLogin
    {
        private static ModelLogin _instance;

        private ModelLogin()
        {
        }

        public static ModelLogin GetInstance()
        {
            if (_instance == null)
            {
                _instance = new ModelLogin();
            }
            return _instance;
        }

        /// <summary>
        /// 登录完成
        /// </summary>
        public bool IsLogin { get; set; }

        /// <summary>
        /// 登录名称
        /// </summary>
        public string Name { get; set; }

    }
}
