using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// DGV显示接口
    /// </summary>
    /// <typeparam name="T">DataGridView控件类型</typeparam>
    /// <typeparam name="A">DataTable表数据</typeparam>
    public interface IDgvShow<T, A>
    {
        /// <summary>
        /// 显示数据的方法，接受两个泛型参数和一个
        /// </summary>
        /// <param name="t">DataGridView控件类型</param>
        /// <param name="a">DataTable表数据</param>
        /// <param name="seachText">搜索文本</param>
        void Show(T t, A a, string seachText);

        /// <summary>
        /// 分页显示数据
        /// </summary>
        /// <param name="t">DataGridView控件类型</param>
        /// <param name="a">DataTable表数据</param>
        /// <param name="curPage">当前页码</param>
        /// <param name="maxRow">每页最大行数</param>
        /// <param name="seachText">搜索文本</param>
        void PageShow(T t, A a, int curPage, int maxRow, string seachText);

        /// <summary>
        /// 获取总页数
        /// </summary>
        /// <param name="a">泛型参数</param>
        /// <param name="maxRow">每页最大行数</param>
        /// <returns></returns>
        int GetPageCount(A a, int maxRow);
    }



}
