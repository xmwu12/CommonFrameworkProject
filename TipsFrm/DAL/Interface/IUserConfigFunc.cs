using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 用户配置方法选择接口
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IUserConfigFunc<T> where T : class
    {

        /// <summary>
        /// JSON保存系统配置
        /// </summary>
        /// <param name="t"></param>
        /// <param name="path"></param>
        ModelResult SaveInfoConfigByJson(List<T> t, string path);
        /// <summary>
        /// Csv保存系统配置
        /// </summary>
        /// <param name="t"></param>
        /// <param name="path"></param>
        ModelResult SaveInfoConfigByCsv(List<T> t, string path);

        /// <summary>
        /// JSON读取系统配置
        /// </summary>
        /// <param name="t"></param>
        /// <param name="path"></param>
        ModelResults<T> ReadInfoConfigByJson(string path);
        /// <summary>
        /// Csv读取系统配置
        /// </summary>
        /// <param name="t"></param>
        /// <param name="path"></param>
        ModelResults<T> ReadInfoConfigByCsv(string path);
    }
}
