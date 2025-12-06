using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HZH_Controls.Controls
{
    /// <summary>
    /// PLC控件接口
    /// </summary>
    internal interface IPlcControl
    {
        /// <summary>
        /// 刷新状态数据
        /// </summary>
        /// <param name="allPlcItem"></param>
        void RefreshStatue(List<BaseReadLabelPlcData> allPlcData);
    }
}
