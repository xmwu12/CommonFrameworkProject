using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Config;

namespace TipsFrm
{
    /// <summary>
    /// 系统信息实体类
    /// </summary>
    public class ModelInfo
    {
        /// <summary>
        /// 信息代号
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 信息内容
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// 深拷贝
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public virtual T Clone<T>() where T : class
        {
            JsonSerializeCtrl<T> jsonSer = new JsonSerializeCtrl<T>();//序列化实例化
            var se = jsonSer.Serialize(this as T);//序列化
            JsonDeSerializeCtrl<T> jsonDeSer = new JsonDeSerializeCtrl<T>();//反序列化实例化
            return jsonDeSer.DeSerialize(se);//反序列化
        }
    }
}
