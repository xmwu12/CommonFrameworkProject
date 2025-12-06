using Config;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TipsFrm.Model;

namespace TipsFrm
{
    /// <summary>
    /// 触发信息实体类
    /// </summary>
    public class ModelTriggerInfo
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
        /// 信息类型
        /// </summary>
        public EmInfoType InfoType { get; set; }

        /// <summary>
        /// 等级
        /// </summary>
        public EmLevel Level { get; set; }

        /// <summary>
        /// 生成时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 是否结束
        /// </summary>
        public bool IsFin { get; set; }

        /// <summary>
        /// 深拷贝
        /// </summary>
        /// <returns></returns>
        public virtual T Clone<T>() where T : ModelTriggerInfo
        {
            JsonSerializeCtrl<T> jsonSer = new JsonSerializeCtrl<T>();//序列化
            var se = jsonSer.Serialize(this as T);//序列化
            JsonDeSerializeCtrl<T> jsonDeSer = new JsonDeSerializeCtrl<T>();//反序列化
            var g = jsonDeSer.DeSerialize(se);//序列化
            return g;
        }
    }
}
