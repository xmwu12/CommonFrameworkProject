using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Config;

namespace CommunicationManagerment
{
    /// <summary>
    /// 功能码
    /// </summary>
    public enum EmFunc
    {
        H01, H02, H03, H04, H05, H06, H0F, H10
    }

    public class ValModbus : Val16Hex
    {
        /// <summary>
        /// Modbus 设备站号
        /// </summary>
        public int Station { get; set; }

        /// <summary>
        /// 变量克隆(深拷贝)
        /// </summary>
        /// <returns></returns>
        public ValModbus Clone()
        {
            JsonSerializeCtrl<ValModbus> jsonSer = new JsonSerializeCtrl<ValModbus>();//序列化
            var se = jsonSer.Serialize(this);//序列化
            JsonDeSerializeCtrl<ValModbus> jsonDeSer = new JsonDeSerializeCtrl<ValModbus>();//反序列化
            var g = jsonDeSer.DeSerialize(se);//反序列化
            return g;
        }
    }
}
