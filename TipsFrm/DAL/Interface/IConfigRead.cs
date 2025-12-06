using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 委托用来获取外部方法
    /// </summary>
    public delegate List<T> DelegateReadFunc<T>() where T : class;

    /// <summary>
    /// 配置读取接口
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IConfigRead<T> where T : class
    {
        ModelResults<T> Read(DelegateReadFunc<T> readFunc);
    }
}
