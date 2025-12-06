using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Config
{
    public interface IConfig<T>
    {
        /// <summary>
        /// 保存实体配置
        /// </summary>
        /// <param name="model">model</param>
        /// <param name="path">路径</param>
        void SaveConfig(T model, string path);
        /// <summary>
        /// 保存实体集合配置
        /// </summary>
        /// <param name="models">实体集合</param>
        /// <param name="path">路径</param>
        void SaveConfigs(List<T> models, string path);
        /// <summary>
        /// 读取实体配置
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        T ReadConfig(string path);
        /// <summary>
        /// 读取实体集合配置
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        List<T> ReadConfigs(string path);

    }
}
