using CommonMethod;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CommunicationManagerment
{
    public class ModbusTcp : IMasterFactory
    {
        public ModbusTcp()
        {

        }
        public object Master { get; set; } = new MasterModbusTcp();
        public List<object> Slaves { get; set; } = new List<object>();
        public List<object> Vals { get; set; } = new List<object>();

        public string TitleMaster { get; } = "ModbusTcp主站";

        public string TitleSalve { get; } = "ModbusTcp客户端";

        public string TitleVal { get; } = "ModbusTcp变量表";

        public string ShowSlaveForm { get; } = "TcpViewSlave";

        public string ShowViewValForm { get; } = "ViewVal";

        public void MasterCreate()
        {
            if (Master != null || (MasterModbusTcp)Master == default)
            {
                Master = new MasterModbusTcp()
                {
                    IsConnect = false,
                    Key = Guid.NewGuid(),
                    Name = "ModbusTCP主站"
                };
            }
        }

        public void SlaveChangeName(Guid key, string name)
        {
            //获取对应KEY的客户端
            var index = Slaves.FindIndex(s => ((SalveModbusTcp)s).Key == key);
            ((SalveModbusTcp)Slaves[index]).Name = name;
        }

        public void SlaveCreate(string address, int port)
        {
            Slaves.Add(new SalveModbusTcp()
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
            var index = Slaves.FindIndex(s => ((SalveModbusTcp)s).Key == key);
            Slaves.Remove(Slaves[index]);
        }

        public object SlaveGetSlave(Guid key)
        {
            return Slaves.Find(s => ((SalveModbusTcp)s).Key == key);
        }

        public void UpdateSlave(Guid key, string address, int port, int overTime)
        {
            int index = Slaves.FindIndex(s => ((SalveModbusTcp)s).Key == key);
            ((SalveModbusTcp)Slaves[index]).IpAddress = address;
            ((SalveModbusTcp)Slaves[index]).Port = port;
            ((SalveModbusTcp)Slaves[index]).OverTime = overTime;
        }

        public void ValClear(Guid salveKey)
        {
            if (Vals != null)
            {
                var salveVals = Vals.FindAll(s => ((ValModbusTcp)s).SalveKey == salveKey);
                for (int i = 0; i < salveVals.Count; i++)
                {
                    Vals.Remove(salveVals[i]);
                }
            }
        }

        public void ValCreate(Guid salveKey)
        {
            int index = 0;

            var salveVals = Vals.FindAll(s => ((ValModbusTcp)s).SalveKey == salveKey);
            //升序排序
            DataHelper.AscSort<object>(salveVals, "Index");

            if (salveVals != null && salveVals.Count != 0)
            {
                DataHelper.AscSort<object>(salveVals, "Index");
                index = ((ValModbusTcp)salveVals[salveVals.Count - 1]).Index + 1;
            }

            Vals.Add(new ValModbusTcp()
            {
                Key = Guid.NewGuid(),     //KEY 
                SalveKey = salveKey,
                Station = 255,                 //站号
                //Function = EmFucn.H03,          //03功能码
                SendCount = 1,                   //重发次数
                Adress = 0,                   //地址
                CircleTime = 500,                 //循环周期
                Index = index,                   //变量索引
                Length = 1,                   //数据长度
                Mode = EmMode.CircleRead,       //触发模式
                Name = "slave"            //名称

            });

            DataHelper.DataSequenceRearrang<object>(salveVals, "Index");
        }

        public void ValDelele(Guid key, Guid salveKey)
        {
            int index = Vals.FindIndex(s => ((ValModbusTcp)s).Key == key
                                        && ((ValModbusTcp)s).SalveKey == salveKey);
            Vals.Remove(Vals[index]);
            var salveVals = Vals.FindAll(s => ((ValModbusTcp)s).SalveKey == salveKey);
            DataHelper.DataSequenceRearrang<object>(salveVals, "Index");
        }

        public void ValDownMove(Guid key, Guid salveKey)
        {
            if (Vals == null) return;

            var salveVals = Vals.FindAll(s => ((ValModbusTcp)s).SalveKey == salveKey);
            //升序排序
            DataHelper.AscSort<object>(salveVals, "Index");
            //获取索引
            int index = salveVals.FindIndex(s => ((ValModbusTcp)s).Key == key);
            if (index > 0)
            {
                //索引互换
                ((ValModbusTcp)salveVals[index + 1]).Index = index;
                ((ValModbusTcp)salveVals[index]).Index = index + 1;
            }
        }

        public List<object> ValGetVals(Guid salveKey)
        {
            if (Vals == null)
                return new List<object>();

            var salveVals = Vals.FindAll(s => ((ValModbusTcp)s).SalveKey == salveKey);

            //升序排序
            DataHelper.AscSort<object>(salveVals, "Index");
            return salveVals;
        }

        public void ValImportCsv(string text, Guid salveKey)
        {
            var salveVals = Vals.FindAll(s => ((ValModbusTcp)s).SalveKey == salveKey);
            //清空变量
            for (int i = 0; i < salveVals.Count; i++)
            {
                Vals.Remove(salveVals[i]);
            }

            CsvFunc csv = new CsvFunc();
            var csvs = csv.CsvToModel<CsvVal>(text);
            for (int i = 0; i < csvs.Count; i++)
            {

                Vals.Add(new ValModbusTcp()
                {
                    Key = Guid.NewGuid(),     //KEY 
                    SalveKey = salveKey,
                    Station = csvs[i].Station,                 //站号
                    SendCount = 1,                   //重发次数
                    Adress = csvs[i].Adress,                   //地址
                    CircleTime = csvs[i].CircleTime,                 //循环周期
                    Length = csvs[i].Length,                   //数据长度
                    Mode = (EmMode)Enum.Parse(typeof(EmMode), csvs[i].Mode.ToString()),       //触发模式
                    ValType = (EmValType)Enum.Parse(typeof(EmValType), csvs[i].ValType.ToString()),
                    Name = csvs[i].Name,          //名称
                    Index = i + 1
                }); ;


            }
        }

        public void ValInsert(Guid key, Guid salveKey)
        {
            if (Vals == null) return;

            var salveVals = Vals.FindAll(s => ((ValModbusTcp)s).SalveKey == salveKey);

            //升序排序
            DataHelper.AscSort<object>(salveVals, "Index");
            //获取索引
            int index = salveVals.FindIndex(s => ((ValModbusTcp)s).Key == key);

            var val = new ValModbusTcp()
            {
                Key = Guid.NewGuid(),     //KEY 
                SalveKey = salveKey,
                Station = 255,                 //站号
                //Function = EmFucn.H03,          //03功能码
                SendCount = 1,                   //重发次数
                Adress = 0,                   //地址
                CircleTime = 500,                 //循环周期
                Index = index,                   //变量索引
                Length = 1,                   //数据长度
                Mode = EmMode.CircleRead,       //触发模式
                Name = "slave"            //名称

            };

            //插入变量
            Vals.Add(val);
            DataHelper.DataSequenceRearrang<object>(salveVals, "Index");
        }

        public string ValOutputCsv(Guid salveKey)
        {
            List<CsvVal> csvs = new List<CsvVal>();
            var salveVals = Vals.FindAll(s => ((ValModbusTcp)s).SalveKey == salveKey);
            for (int i = 0; i < salveVals.Count; i++)
            {
                CsvVal csvVal = new CsvVal()
                {
                    Adress = ((ValModbusTcp)salveVals[i]).Adress,
                    CircleTime = ((ValModbusTcp)salveVals[i]).CircleTime,
                    Length = ((ValModbusTcp)salveVals[i]).Length,
                    Mode = ((ValModbusTcp)salveVals[i]).Mode.ToString(),
                    Name = ((ValModbusTcp)salveVals[i]).Name,
                    ValType = ((ValModbusTcp)salveVals[i]).ValType.ToString(),
                    Station = ((ValModbusTcp)salveVals[i]).Station
                };

                csvs.Add(csvVal);
            }

            CsvFunc csv = new CsvFunc();
            return csv.ModelToCsv<CsvVal>(csvs);
        }

        public void ValUpMove(Guid key, Guid salveKey)
        {
            if (Vals == null) return;
            var salveVals = Vals.FindAll(s => ((ValModbusTcp)s).SalveKey == salveKey);
            //升序排序
            DataHelper.AscSort<object>(salveVals, "Index");
            //获取索引
            int index = salveVals.FindIndex(s => ((ValModbusTcp)s).Key == key);
            if (index > 0)
            {
                //索引互换
                ((ValModbusTcp)salveVals[index - 1]).Index = index;
                ((ValModbusTcp)salveVals[index]).Index = index - 1;
            }
        }
    }
}
