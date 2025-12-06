using HslCommunication;
using HslCommunication.ModBus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    /// <summary>
    /// ModbusTcp通讯处理,ModbusTcpNet实现
    /// </summary>
    public class ModbusTcpCommonHsl : ICommunication<SalveModbusTcp, ValModbusTcp>
    {
        /// <summary>
        /// ModbusTcp从站声明
        /// </summary>
        private ModbusTcpNet busTcpClient = null;

        /// <summary>
        /// 构造函数
        /// </summary>
        public ModbusTcpCommonHsl()
        {

        }

        public Result<SalveModbusTcp> Connect(SalveModbusTcp salve)
        {
            Result<SalveModbusTcp> result = new Result<SalveModbusTcp>();

            busTcpClient?.ConnectClose(); //先关闭连接，防止重复连接
            //这行代码的意思是在busTcpClient不为null的情况下，调用ConnectClose方法。ConnectClose方法的作用是关闭当前的Modbus TCP连接。
            //这里使用了空值传播运算符（?.），它在busTcpClient变量为null时不会执行ConnectClose方法，而是直接跳过这行代码。这是一种防止空引用异常的安全编程方式。
            busTcpClient = new ModbusTcpNet(salve.IpAddress, Convert.ToInt32(salve.Port), 1); //重新实例化ModbusTcpNet对象
            busTcpClient.DataFormat = HslCommunication.Core.DataFormat.CDAB;    //设置数据格式为CDAB

            try
            {
                OperateResult conncet = busTcpClient.ConnectServer();
                result.Val = salve;
                result.Success = conncet.IsSuccess;
                if (!result.Success)
                {
                    result.ErrorMessage = "TCP从站连接异常";
                }
            }
            catch (Exception ex)
            {
                result.Val = salve;
                result.Success = false;
                result.ErrorMessage = $"连接失败...失败原因:{ex.Message}";

                return result;
            }

            return result;
        }

        public void Disconnect(SalveModbusTcp salve)
        {
            //断开连接
            busTcpClient.ConnectClose();
        }

        static object _lock = new object();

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

                        var value = busTcpClient.ReadCoil((data.Adress + i).ToString());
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

                        var value1 = busTcpClient.ReadInt16((data.Adress + i).ToString());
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

                        var value2 = busTcpClient.ReadInt32((data.Adress + i * 2).ToString());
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

                        var value3 = busTcpClient.ReadFloat((data.Adress + i * 2).ToString());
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
                    var value4 = busTcpClient.ReadString(data.Adress.ToString(), Convert.ToUInt16(data.Length));
                    if (value4.IsSuccess)
                    {
                        byte[] bytes = Encoding.UTF8.GetBytes((value4.Content).ToString());
                        for (int i = 0; i < bytes.Length; i = i + 2)
                        {
                            if (i + 1 <= bytes.Length - 1)
                            {
                                byte a = bytes[i];
                                bytes[i] = bytes[i + 1];
                                bytes[i + 1] = a;
                            }
                        }

                        value4.Content = Encoding.UTF8.GetString(bytes);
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

                        //var value1 = busTcpClient.Write((data.Adress + i).ToString(), (bool)data.WriteValue[i]);
                        //statue = ValResult(data, value1, ref result);
                        //if (!statue) return result;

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

                        var value1 = busTcpClient.Write((data.Adress + i).ToString(), Convert.ToInt16(data.WriteValue[i]));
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

                        var value2 = busTcpClient.Write((data.Adress + i * 2).ToString(), Convert.ToInt32(data.WriteValue[i]));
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

                        var value2 = busTcpClient.Write((data.Adress + i * 2).ToString(), Convert.ToSingle(data.WriteValue[i]));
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


                    var value4 = busTcpClient.Write(data.Adress.ToString(), r);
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


        private bool ValResult<Type>(ValModbusTcp val, OperateResult<Type> iotResult, ref Result<ValModbusTcp> result)
        {
            result = new Result<ValModbusTcp>();

            result.Success = iotResult.IsSuccess; //返回状态
                                                  //成功则新增信息
            if (iotResult.IsSuccess)
            {
                val.IsConnect = true;
                val.ReadValue.Add(iotResult.Content);
            }
            else
            {
                val.IsConnect = false;
                result.ErrorCode = iotResult.ErrorCode; //异常代码
                result.ErrorMessage = iotResult.Message;  //异常消息
                result.Val = val;
            }

            return iotResult.IsSuccess;

            //ValResult<type>: 方法名，其中<type> 是一个泛型参数，表示输入的OperateResult对象中携带的数据类型。
            //ValModbusTcp val: 一个ValModbusTcp对象，代表要处理的Modbus TCP通信单元。
            //OperateResult<type> iotResult: 一个OperateResult对象，代表Modbus TCP通信操作的结果。
            //ref Result<valmodbustcp> result: 一个Result<valmodbustcp> 对象的引用，用于存储最终的处理结果。
            //ValResult方法的主要功能是处理Modbus TCP通信操作的结果，并将结果记录到Result<valmodbustcp> 对象中。
            //如果通信操作成功，方法会将读取到的值添加到ValModbusTcp对象的ReadValue列表中；
            //如果通信操作失败，方法会记录错误信息。最后，该方法返回通信操作的成功状态。
            //这个方法提供了一种统一的方式来处理不同类型的Modbus通信结果。
        }

        private bool ValResult(ValModbusTcp val, OperateResult iotResult, ref Result result)
        {
            result = new Result();

            result.Success = iotResult.IsSuccess; //返回状态
            result.ErrorCode = iotResult.ErrorCode; //异常代码
            result.ErrorMessage = iotResult.Message;  //异常消息

            if (iotResult.IsSuccess)
            {
                val.IsConnect = true;
            }
            else
            {
                val.IsConnect = false;
            }

            return iotResult.IsSuccess;

        }
    }
}
