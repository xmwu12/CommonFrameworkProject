using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 系统信息读取
    /// </summary>
    public class SysInfoRead : IConfigRead<ModelInfo>
    {
        public ModelResults<ModelInfo> Read(DelegateReadFunc<ModelInfo> readFunc)
        {
            if (readFunc == null)
            {
                return new ModelResults<ModelInfo> { isErr = true, isFin = true, ErrMsg = "外部方法调用为空", GetTs = null };
            } 
            var model = readFunc();//获取模型

            return new ModelResults<ModelInfo> { isErr = false, isFin = true, ErrMsg = "已完成", GetTs = model };
        }
    }
}
