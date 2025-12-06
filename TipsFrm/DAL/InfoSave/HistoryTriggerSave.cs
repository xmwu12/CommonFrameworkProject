using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 历史数据保存
    /// </summary>
    public class HistoryTriggerSave : IConfigSave<ModelTriggerInfo>
    {
        public ModelResult Save(DelegateSaveFunc<ModelTriggerInfo> getFuc, List<ModelTriggerInfo> t)
        {
            if (getFuc == null)
            {
                return new ModelResult { isErr = true, isFin = true, ErrMsg = "外部方法调用为空" };
            }

            getFuc(t);

            return new ModelResult { isErr = false, isFin = true, ErrMsg = "已完成" };
        }
    }
}
