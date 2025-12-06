using Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    public enum EmMonitorType
    {
        Title, //标题名称
        Val    //值
    }
    public class MonitorVal
    {
        public EmMonitorType MonitorType { get; set; }

        public Guid Key { get; set; }

        public Guid SalveKey { get; set; }

       // public EmMaster MasterType { get; set; }

        public string Name { get; set; }

        public string Adress { get; set; }

        public string ValType { get; set; }

        public string Length { get; set; }

        public EmMode Satue { get; set; } = EmMode.CircleRead;
        public string IsConnect { get; set; }

        public List<object> Values { get; set; }

        public MonitorVal Clone()
        {
            JsonSerializeCtrl<MonitorVal> jsonSer = new JsonSerializeCtrl<MonitorVal>();//序列化
            var se = jsonSer.Serialize(this);//序列化
            JsonDeSerializeCtrl<MonitorVal> jsonDeSer = new JsonDeSerializeCtrl<MonitorVal>();//反序列化
            var g = jsonDeSer.DeSerialize(se);//序列化

            return g;
        }
    }
}
