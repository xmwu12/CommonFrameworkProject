using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 筛选数据
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    /// <typeparam name="A">条件类型</typeparam>
    public interface ISearch<T, A>
    {
        /// <summary>
        /// 返回找到的结果
        /// </summary>
        /// <param name="a">条件类型</param>
        /// <returns></returns>
        List<T> Secach(A a);
    }

    /// <summary>
    /// 筛选数据
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    /// <typeparam name="A1">筛选条件类型1</typeparam>
    /// <typeparam name="A2">筛选条件类型2</typeparam>
    public interface ISecach<T, A1, A2>
    {
        /// <summary>
        /// 返回找到的结果
        /// </summary>
        /// <param name="a1">条件类型1</param>
        /// <param name="a2">条件类型2</param>
        /// <returns></returns>
        List<T> Secach(A1 a1, A2 a2);
    }
}
