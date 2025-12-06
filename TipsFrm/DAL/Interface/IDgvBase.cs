using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// DGV基础配置接口
    /// </summary>
    /// <typeparam name="T">数据表控件类</typeparam>
    public interface IDgvBase<T>
    {
        /// <summary>
        /// 基础配置
        /// </summary>
        /// <param name="t"></param>
        void Base(T t);
    }
}
