using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    /// <summary>
    /// DGV显示接口
    /// </summary>
    /// <typeparam name="T">datagridview</typeparam>
    /// <typeparam name="A">datatable</typeparam>
    public interface IDgvShow<T,A>
    {
        /// <summary>
        /// 显示
        /// </summary>
        /// <param name="t"></param>
        /// <param name="a"></param>
        /// <param name="seachText"></param>
        void Show(T t, A a, string seachText);
        /// <summary>
        /// 页面切换显示
        /// </summary>
        /// <param name="t"></param>
        /// <param name="a"></param>
        /// <param name="curPage"></param>
        /// <param name="maxRow"></param>
        /// <param name="seachText"></param>
        void PageShow(T t, A a, int curPage, int maxRow, string seachText);
        /// <summary>
        /// 获取页面数量
        /// </summary>
        /// <param name="a"></param>
        /// <returns></returns>
        int GetPageCount(A a, int maxRow);
    }
}
