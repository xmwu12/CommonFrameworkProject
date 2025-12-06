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
    public class UserRefreshInfo : IUserRefreshInfo
    {
        /// <summary>
        /// 是否开始实时刷新
        /// </summary>
        bool isStart = false;

        public void End()
        {
            isStart = false;
        }

        public void Start(IUserTriggerInfo<ModelTriggerInfo> useTrigger)
        {
            //if (!isStart)
            //{
            //    var records = new List<ModelTriggerInfo>();
            //    Task.Run(() =>
            //    {
            //        while (isStart)
            //        {
            //            if (!(records.Count == UserTriggerInfo. ))
            //        }
            //    });
            //}
        }
    }
}
