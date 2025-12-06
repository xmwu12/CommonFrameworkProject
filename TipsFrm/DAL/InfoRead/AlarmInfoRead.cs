using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    public class AlarmInfoRead : IConfigRead<AlarmInfo>
    {
        public ModelResults<AlarmInfo> Read(DelegateReadFunc<AlarmInfo> readFunc)
        {
            if (readFunc == null)
            {
                return new ModelResults<AlarmInfo> { isErr = true, isFin = true, ErrMsg = "外部方法调用为空", GetTs = null };
            }
            var model = readFunc();//获取模型

            return new ModelResults<AlarmInfo> { isErr = false, isFin = true, ErrMsg = "已完成", GetTs = model };
        }
    }
}
