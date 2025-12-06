using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 生成配置页面
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IUserCreateConfigPageFunc<T>
    {
        /// <summary>
        /// 生成对应的控件
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        ModelResult Create(T t);
    }
}
