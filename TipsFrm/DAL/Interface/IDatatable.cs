using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TipsFrm
{
    /// <summary>
    /// 数据表接口
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IDatatable
    {
        /// <summary>
        /// 生成数据表
        /// </summary>
        /// <returns></returns>
        DataTable Create();
    }

    /// <summary>
    /// 数据表接口
    /// </summary>
    public interface IDatatable<T>
    {
        /// <summary>
        /// 创建数据表
        /// </summary>
        /// <param name="t">数据实体类</param>
        /// <returns></returns>
        DataTable Create(T t);
    }
}
