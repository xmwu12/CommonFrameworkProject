using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace TipsFrm
{
    /// <summary>
    /// 报警信息实体类
    /// </summary>
    public class AlarmInfo : ModelInfo
    {
        /// <summary>
        /// 报警等级
        /// </summary>
        public EmLevel Level { get; set; }

        /// <summary>
        /// 重写深拷贝
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public override T Clone<T>()
        {
            return base.Clone<T>();
        }
    }
}
