using CommonMethod;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    public class TcpIP : IMasterFactory
    {
        public object Master { get; set; } = new MasterTcpIp();
        public List<object> Slaves { get; set; } = new List<object>();
        public List<object> Vals { get; set; } = new List<object>();

        public string TitleMaster { get; } = "TCPIP客户端";

        public string TitleSalve { get; } = "TCPIP服务端";

        public string TitleVal { get; } = "TCPIP传输配置";

        public void MasterCreate()
        {
            if (Master != null || (MasterTcpIp)Master == default)
            {
                Master = new MasterTcpIp()
                {
                    IsConnect = false,
                    Key = Guid.NewGuid(),
                    Name = "TCPIP客户端"
                };
            }
        }

        public void SlaveChangeName(Guid key, string name)
        {
            //获取对应KEY的客户端
            var index = Slaves.FindIndex(s => ((SalveTcpIp)s).Key == key);
            ((SalveTcpIp)Slaves[index]).Name = name;
        }

        public void SlaveCreate(string address, int port)
        {
            Slaves.Add(new SalveTcpIp()
            {
                Key = Guid.NewGuid(),
                IpAddress = address,
                Port = port,
                Name = $"客户端{address}",
                OverTime = 500
            });
        }

        public void SlaveDelete(Guid key)
        {
            //获取对应KEY的客户端
            var index = Slaves.FindIndex(s => ((SalveTcpIp)s).Key == key);
            Slaves.Remove(Slaves[index]);
        }

        public object SlaveGetSlave(Guid key)
        {
            return Slaves.Find(s => ((SalveTcpIp)s).Key == key);
        }

        public void UpdateSlave(Guid key, string address, int port, int overTime)
        {
            int index = Slaves.FindIndex(s => ((SalveTcpIp)s).Key == key);
            ((SalveTcpIp)Slaves[index]).IpAddress = address;
            ((SalveTcpIp)Slaves[index]).Port = port;
            ((SalveTcpIp)Slaves[index]).OverTime = overTime;
        }

        public void ValClear(Guid salveKey)
        {
            if (Vals != null)
            {
                var salveVals = Vals.FindAll(s => ((ValTcpIp)s).SalveKey == salveKey);
                for (int i = 0; i < salveVals.Count; i++)
                {
                    Vals.Remove(salveVals[i]);
                }
            }
        }

        public void ValCreate(Guid salveKey)
        {
            int index = 0;

            var salveVals = Vals.FindAll(s => ((ValTcpIp)s).SalveKey == salveKey);
            //升序排序
            DataHelper.AscSort<object>(salveVals, "Index");

            if (salveVals != null && salveVals.Count != 0)
            {
                DataHelper.AscSort<object>(salveVals, "Index");
                index = ((ValTcpIp)salveVals[salveVals.Count - 1]).Index + 1;
            }

            Vals.Add(new ValTcpIp()
            {
                Key = Guid.NewGuid(),     //KEY 
                SalveKey = salveKey,
                //Function = EmFucn.H03,          //03功能码
                SendCount = 1,                   //重发次数
                CircleTime = 500,                 //循环周期
                Index = index,                   //变量索引
                Mode = EmMode.ReadAndWrite,       //触发模式
                Name = "slave"            //名称

            });
        }

        public void ValDelele(Guid key, Guid salveKey)
        {
            int index = Vals.FindIndex(s => ((ValTcpIp)s).Key == key
                                         && ((ValTcpIp)s).SalveKey == salveKey);
            Vals.Remove(Vals[index]);
            DataHelper.DataSequenceRearrang<object>(Vals, "Index");
        }

        public void ValDownMove(Guid key, Guid salveKey)
        {
            if (Vals == null) return;

            var salveVals = Vals.FindAll(s => ((ValTcpIp)s).SalveKey == salveKey);
            //升序排序
            DataHelper.AscSort<object>(salveVals, "Index");
            //获取索引
            int index = salveVals.FindIndex(s => ((ValTcpIp)s).Key == key);
            if (index > 0)
            {
                //索引互换
                ((ValTcpIp)salveVals[index + 1]).Index = index;
                ((ValTcpIp)salveVals[index]).Index = index + 1;
            }
        }

        public List<object> ValGetVals(Guid salveKey)
        {
            if (Vals == null)
                return new List<object>();

            var salveVals = Vals.FindAll(s => ((ValTcpIp)s).SalveKey == salveKey);

            //升序排序
            DataHelper.AscSort<object>(salveVals, "Index");
            return salveVals;
        }

        public void ValImportCsv(string text, Guid salveKey)
        {
            CsvFunc csv = new CsvFunc();
            Vals = csv.CsvToModel<object>(text);
        }

        public void ValInsert(Guid key, Guid salveKey)
        {
            if (Vals == null) return;

            var salveVals = Vals.FindAll(s => ((ValTcpIp)s).SalveKey == salveKey);

            //升序排序
            DataHelper.AscSort<object>(salveVals, "Index");
            //获取索引
            int index = salveVals.FindIndex(s => ((ValTcpIp)s).Key == key);

            var val = new ValTcpIp()
            {
                Key = Guid.NewGuid(),     //KEY 
                SalveKey = salveKey,
                //Function = EmFucn.H03,          //03功能码
                SendCount = 1,                   //重发次数
                CircleTime = 500,                 //循环周期
                Index = index,                   //变量索引
                Mode = EmMode.CircleRead,       //触发模式
                Name = "slave"            //名称

            };

            //插入变量
            Vals.Add(val);
            DataHelper.DataSequenceRearrang<object>(salveVals, "Index");

        }

        public string ValOutputCsv(Guid salveKey)
        {
            CsvFunc csv = new CsvFunc();
            return csv.ModelToCsv<object>(Vals);
        }

        public void ValUpMove(Guid key, Guid salveKey)
        {
            if (Vals == null) return;
            var salveVals = Vals.FindAll(s => ((ValTcpIp)s).SalveKey == salveKey);
            //升序排序
            DataHelper.AscSort<object>(salveVals, "Index");
            //获取索引
            int index = salveVals.FindIndex(s => ((ValTcpIp)s).Key == key);
            if (index > 0)
            {
                //索引互换
                ((ValTcpIp)salveVals[index - 1]).Index = index;
                ((ValTcpIp)salveVals[index]).Index = index - 1;
            }
        }
    }
}
