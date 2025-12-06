using IoTClient.Clients.Modbus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.AxHost;

namespace CommunicationManagerment
{
    public class ModbusTcpCommlotClient : ICommunication<SalveModbusTcp, ValModbusTcp>
    {
        /// <summary>
        /// mobusTcp从站声明
        /// </summary>
        private ModbusTcpClient _client;

        //构造函数
        public ModbusTcpCommlotClient()
        {

        }

        public Result<SalveModbusTcp> Connect(SalveModbusTcp salve)
        {

            Result<SalveModbusTcp> result = new Result<SalveModbusTcp>();

            if (_client != null && _client.Connected)
            {
                result.Val = salve;
                result.Success = true;
                return result;
            }


            //配置modbusTcp客户端
            _client = new ModbusTcpClient(salve.IpAddress,
                                          Convert.ToInt32(salve.Port),
                                          1500,
                                          IoTClient.Enums.EndianFormat.CDAB,
                                          false);
            //增加从站异常事件
            //_client.WarningLog += new IoTClient.LoggerDelegate(LoggerDelegate);
            //从站打开

            _client.Open();
            result.Val = salve;
            result.Success = _client.Connected;
            if (!result.Success) result.ErrorMessage = "TCP从站连接异常";

            return result;
        }

        public void Disconnect(SalveModbusTcp salve)
        {
            _client.Close();
        }


        static object _lock = new object();

        /// <summary>
        /// 读取数据分析
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public Result<ValModbusTcp> ReadData(ValModbusTcp data)
        {
            //lock (_lock)
            //{
            //返回结果
            Result<ValModbusTcp> result = new Result<ValModbusTcp>();

            data.ReadValue.Clear();
            data.WriteValue.Clear();

            switch (data.ValType)
            {
                //读单线圈
                case EmValType.Bool:

                    #region 布尔量读取

                    for (int i = 0; i < data.Length; i++)
                    {
                        var value = _client.ReadCoil((data.Adress + i).ToString(), Convert.ToByte(data.Station), 1);
                        var statue = ValResult<bool>(data, value, ref result);
                        if (!statue) return result;

                    }

                    result.ErrorCode = 0; //异常代码
                    result.ErrorMessage = "";  //异常消息
                    result.Val = data;
                    return result;

                #endregion

                //读寄存器
                case EmValType.Int16:

                    #region 整形16位读取

                    for (int i = 0; i < data.Length; i++)
                    {
                        bool statue = false;

                        var value1 = _client.ReadInt16((data.Adress + i).ToString(), Convert.ToByte(data.Station), 3);
                        statue = ValResult<short>(data, value1, ref result);
                        if (!statue)
                            return result;
                    }

                    result.ErrorCode = 0; //异常代码
                    result.ErrorMessage = "";  //异常消息             
                    result.Val = data;
                    return result;

                #endregion

                //读寄存器
                case EmValType.Int32:

                    #region 整形32位读取

                    for (int i = 0; i < data.Length; i++)
                    {
                        bool statue = false;

                        var value2 = _client.ReadInt32((data.Adress + i * 2).ToString(), Convert.ToByte(data.Station), 3);
                        statue = ValResult<int>(data, value2, ref result);
                        if (!statue) return result;

                    }

                    result.ErrorCode = 0; //异常代码
                    result.ErrorMessage = "";  //异常消息
                    result.Val = data;
                    return result;

                #endregion


                //读浮点寄存器
                case EmValType.Double:

                    #region 浮点读取

                    for (int i = 0; i < data.Length; i++)
                    {
                        bool statue = false;

                        var value3 = _client.ReadFloat((data.Adress + i * 2).ToString(), Convert.ToByte(data.Station), 3);
                        statue = ValResult<float>(data, value3, ref result);
                        if (!statue) return result;

                    }

                    result.ErrorCode = 0; //异常代码
                    result.ErrorMessage = "";  //异常消息
                    result.Val = data;
                    return result;

                #endregion

                //读字符串
                case EmValType.String:
                    var value4 = _client.ReadString(data.Adress.ToString(), Convert.ToByte(data.Station), 3, Encoding.UTF8, Convert.ToUInt16(data.Length));
                    if (value4.IsSucceed)
                    {
                        byte[] bytes = Encoding.UTF8.GetBytes((value4.Value).ToString());
                        for (int i = 0; i < bytes.Length; i = i + 2)
                        {
                            if (i + 1 <= bytes.Length - 1)
                            {
                                byte a = bytes[i];
                                bytes[i] = bytes[i + 1];
                                bytes[i + 1] = a;
                            }
                        }

                        value4.Value = Encoding.UTF8.GetString(bytes);
                    }

                    var statue1 = ValResult<String>(data, value4, ref result);
                    if (!statue1) return result;

                    result.ErrorCode = 0; //异常代码
                    result.ErrorMessage = "";  //异常消息
                    result.Val = data;
                    return result;
                default:
                    result.Val = data;
                    return result;
            }
            // }
        }

        /// <summary>
        /// 发送数据分析
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public Result WriteData(ValModbusTcp data)
        {

            //lock (_lock)
            //{
            //返回结果
            Result result = new Result();

            data.ReadValue.Clear();

            switch (data.ValType)
            {

                //写多线圈
                case EmValType.Bool:

                    #region 写布尔量

                    for (int i = 0; i < data.Length; i++)
                    {
                        bool statue = false;

                        var value1 = _client.Write((data.Adress + i).ToString(), (bool)data.WriteValue[i], Convert.ToByte(data.Station), 5);
                        statue = ValResult(data, value1, ref result);
                        if (!statue) return result;

                    }

                    result.ErrorCode = 0; //异常代码
                    result.ErrorMessage = "";  //异常消息
                    return result;

                #endregion

                //写单个寄存器
                case EmValType.Int16:

                    #region 写16位整形寄存器

                    for (int i = 0; i < data.Length; i++)
                    {
                        bool statue = false;

                        var value1 = _client.Write((data.Adress + i).ToString(), Convert.ToInt16(data.WriteValue[i]), Convert.ToByte(data.Station), 16);
                        statue = ValResult(data, value1, ref result);
                        if (!statue)
                            return result;
                    }

                    result.ErrorCode = 0; //异常代码
                    result.ErrorMessage = "";  //异常消息
                    return result;

                #endregion

                //写多寄存器
                case EmValType.Int32:

                    #region 写32位整形寄存器

                    for (int i = 0; i < data.Length; i++)
                    {
                        bool statue = false;

                        var value2 = _client.Write((data.Adress + i * 2).ToString(), Convert.ToInt32(data.WriteValue[i]), Convert.ToByte(data.Station), 16);
                        statue = ValResult(data, value2, ref result);
                        if (!statue)
                            return result;

                    }

                    result.ErrorCode = 0; //异常代码
                    result.ErrorMessage = "";  //异常消息
                    return result;

                #endregion

                //写多寄存器
                case EmValType.Double:

                    #region 写浮点寄存器

                    for (int i = 0; i < data.Length; i++)
                    {
                        bool statue = false;

                        var value2 = _client.Write((data.Adress + i * 2).ToString(), Convert.ToSingle(data.WriteValue[i]), Convert.ToByte(data.Station), 16);
                        statue = ValResult(data, value2, ref result);
                        if (!statue) return result;

                    }

                    result.ErrorCode = 0; //异常代码
                    result.ErrorMessage = "";  //异常消息
                    return result;

                #endregion
                //读字符串
                case EmValType.String:

                    string b = data.WriteValue[0].ToString();
                    //if (data.WriteValue[0].ToString().Length % 2 == 1)
                    //{
                    //    b = b + Encoding.UTF8.GetString(new byte[] { 0 });
                    //}

                    for (int i = 0; i < data.Length - data.WriteValue[0].ToString().Length; i++)
                    {
                        b = b + Encoding.UTF8.GetString(new byte[] { 0 });
                    }

                    byte[] bytes = Encoding.UTF8.GetBytes(b);

                    //if(bytes.Count%2==1)
                    //{
                    //    bytes.Add(0);
                    //}

                    for (int i = 0; i < bytes.Length; i = i + 2)
                    {
                        if (i + 1 <= bytes.Length - 1)
                        {
                            byte a = bytes[i];
                            bytes[i] = bytes[i + 1];
                            bytes[i + 1] = a;
                        }
                    }

                    string r = Encoding.UTF8.GetString(bytes);


                    var value4 = _client.Write(data.Adress.ToString(), r, Convert.ToByte(data.Station), 16, Encoding.UTF8);
                    var statue1 = ValResult(data, value4, ref result);
                    if (!statue1) return result;

                    result.ErrorCode = 0; //异常代码
                    result.ErrorMessage = "";  //异常消息
                    return result;
                default:

                    return result;
            }
            // }
        }

        private bool ValResult<Type>(ValModbusTcp val, IoTClient.Result<Type> iotResult, ref Result<ValModbusTcp> result)
        {
            result = new Result<ValModbusTcp>();

            result.Success = iotResult.IsSucceed; //返回状态
                                                  //成功则新增信息
            if (iotResult.IsSucceed)
            {
                val.IsConnect = true;
                val.ReadValue.Add(iotResult.Value);

            }
            else
            {
                val.IsConnect = false;
                result.ErrorCode = iotResult.ErrCode; //异常代码
                result.ErrorMessage = iotResult.Err;  //异常消息
                result.Val = val;
            }

            return iotResult.IsSucceed;

        }

        private bool ValResult(ValModbusTcp val, IoTClient.Result iotResult, ref Result result)
        {
            result = new Result();

            result.Success = iotResult.IsSucceed; //返回状态
            result.ErrorCode = iotResult.ErrCode; //异常代码
            result.ErrorMessage = iotResult.Err;  //异常消息

            if (iotResult.IsSucceed)
            {
                val.IsConnect = true;

            }
            else
            {
                val.IsConnect = false;
            }

            return iotResult.IsSucceed;

        }

        /// <summary>
        /// 从站异常事件
        /// </summary>
        /// <param name="name"></param>
        /// <param name="ex"></param>
        private void LoggerDelegate(string name, Exception ex = null)
        {

        }
    }
}
