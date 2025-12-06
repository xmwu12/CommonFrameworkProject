using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    public class UserConfigFunc<T> : IUserConfigFunc<T> where T : class
    {
        public ModelResults<T> ReadInfoConfigByCsv(string path)
        {
            ReadConfig<T> readConfig = new ReadConfig<T>();//实例化读取配置类
            return readConfig.ReadByCsv(path);
        }

        public ModelResults<T> ReadInfoConfigByJson(string path)
        {
            ReadConfig<T> readConfig = new ReadConfig<T>();//实例化读取配置类
            return readConfig.ReadByJson(path);
        }

        public ModelResult SaveInfoConfigByCsv(List<T> t, string path)
        {
            SaveConfig<T> saveConfig = new SaveConfig<T>();//实例化保存配置类
            return saveConfig.SaveByCsv(t, path);
        }

        public ModelResult SaveInfoConfigByJson(List<T> t, string path)
        {
            SaveConfig<T> saveConfig = new SaveConfig<T>();//实例化保存配置类
            return saveConfig.SaveByJson(t, path);
        }
    }
}
