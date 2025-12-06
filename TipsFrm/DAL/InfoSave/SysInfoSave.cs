using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 系统信息保存
    /// </summary>
    public class SysInfoSave : IConfigSave<ModelInfo>
    {
        /// <summary>
        /// 这段代码的设计思路是通过委托的方式，让外部可以定义如何保存 ModelInfo 列表，
        /// 而 SysInfoSave 类只需要负责检查委托是否为空，然后调用委托来执行保存操作。
        /// </summary>
        /// <param name="getFuc"></param>
        /// <param name="t"></param>
        /// <returns></returns>
        public ModelResult Save(DelegateSaveFunc<ModelInfo> getFuc, List<ModelInfo> t)
        {
            if (getFuc == null)
            {
                return new ModelResult { isErr = true, isFin = true, ErrMsg = "外部方法调用为空" };
            }

            //调用传入的委托（delegate）方法 getFuc，并将列表 t 作为参数传递给这个方法。
            getFuc(t);

            return new ModelResult { isErr = false, isFin = true, ErrMsg = "已完成" }; 
        }
    }
}
