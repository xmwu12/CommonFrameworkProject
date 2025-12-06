using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 报警信息保存
    /// </summary>
    public class AlarmInfoSave : IConfigSave<AlarmInfo>
    {
        public ModelResult Save(DelegateSaveFunc<AlarmInfo> getFuc, List<AlarmInfo> t)
        {
            if (getFuc == null)
            {
                return new ModelResult { isErr = true, isFin = true ,ErrMsg = "外部方法调用为空" }; 
            }

            getFuc(t);

            return new ModelResult { isErr = false, isFin = true ,ErrMsg = "已完成" };
        }
    }
}
