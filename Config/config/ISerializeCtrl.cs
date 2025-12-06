using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Config
{
    public interface ISerializeCtrl<T>
    {
        /// <summary>
        ///序列化
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        string Serialize(T model);


        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        string SerializeList(List<T> models);

    }
}
