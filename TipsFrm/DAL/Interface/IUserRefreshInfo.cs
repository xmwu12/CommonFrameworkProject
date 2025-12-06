using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 实时刷新数据
    /// </summary>
    public interface IUserRefreshInfo
    {
        /// <summary>
        /// 开始实时刷新
        /// </summary>
        /// <param name="useTrigger"></param>
       // void Start(IUseTriggerInfo<ModelTriggerInfo> useTrigger);
        /// <summary>
        /// 结束实时刷新
        /// </summary>
        void End();
    }
}
