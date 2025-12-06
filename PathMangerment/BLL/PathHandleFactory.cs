using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PathMangerment
{
    public class PathHandleFactory
    {
        /// <summary>
        /// 静态工厂方法：创建 IPathHandle 接口的实例
        /// </summary>
        /// <typeparam name="T">实现了IPathHandle 接口的类型的类型</typeparam>
        /// <returns></returns>
        public static IPathHandle Create<T>()
        {
            // 使用反射创建指定类型 T 的实例，并转换为 IPathHandle 接口
            return (IPathHandle)Activator.CreateInstance(typeof(T));
        }
    }
}
