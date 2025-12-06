using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 数据显示接口
    /// </summary>
    /// <typeparam name="T1">DateGridView容器</typeparam>
    /// <typeparam name="T2">数据Model集合</typeparam>
    public interface IShow<T1, T2>
    {
        /// <summary>
        /// 数据显示配置,配置内容如下：
        /// 1、datatable数据表接口IDatatable
        /// 2、datagridview容器基础接口IDgvBase
        /// 3、datagridview容器显示接口IDgvShow
        /// 4、datagridview容器列样式接口IColStyle
        /// </summary>
        /// <returns></returns>
        ModelResult Config();

        /// <summary>
        /// 数据显示接口
        /// </summary>
        /// <param name="select">筛选内容</param>
        /// <param name="curPage">当前显示页</param>
        /// <param name="t2">显示容器</param>
        /// <param name="T">显示集合</param>
        /// <returns></returns>
        ModelResult<int> Show(string select, int curPage, T2 t2, List<T1> t);
    }
}
