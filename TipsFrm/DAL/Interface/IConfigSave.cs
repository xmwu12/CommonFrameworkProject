using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 获取外部方法
    /// </summary>
    public delegate void DelegateSaveFunc<T>(List<T> t) where T : class;

    /// <summary>
    /// 配置保存接口
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IConfigSave<T> where T : class
    {
        ModelResult Save(DelegateSaveFunc<T> getFuc, List<T> t);
    }
}
