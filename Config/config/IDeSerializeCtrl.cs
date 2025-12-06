using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Config
{
    public interface IDeSerializeCtrl<T>
    {
        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        T DeSerialize(string data);

        /// <summary>
        /// 反序列化集合
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        List<T> DeSerializeList(string data);

    }
}
