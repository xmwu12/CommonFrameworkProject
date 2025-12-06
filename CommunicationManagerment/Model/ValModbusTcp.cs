using Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    public  class ValModbusTcp :ValModbus
    {
        /// <summary>
        /// 变量克隆(深拷贝)
        /// </summary>
        /// <returns></returns>
        public ValModbusTcp Clone()
        {
            JsonSerializeCtrl<ValModbusTcp> jsonSer = new JsonSerializeCtrl<ValModbusTcp>();//序列化
            var se = jsonSer.Serialize(this);//序列化
            JsonDeSerializeCtrl<ValModbusTcp> jsonDeSer = new JsonDeSerializeCtrl<ValModbusTcp>();//反序列化
            var g = jsonDeSer.DeSerialize(se);//序列化

            return g;
        }
    }
}
