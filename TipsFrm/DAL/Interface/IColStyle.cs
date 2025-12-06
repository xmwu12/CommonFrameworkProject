using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 样式列表接口
    /// </summary>
    /// <typeparam name="T">DataGridView控件类型</typeparam>
    /// <typeparam name="A">DataTable表数据</typeparam>
    public interface IColStyle<T, A>
    {
        /// <summary>
        /// 设置样式
        /// </summary>
        /// <param name="t">DataGridView控件类型</param>
        /// <param name="a">DataTable表数据</param>
        void ColStyle(T t, A a);
    }
}
