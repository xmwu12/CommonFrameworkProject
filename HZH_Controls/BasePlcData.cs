using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HZH_Controls.Controls
{
    /// <summary>
    /// PLC数据类型
    /// </summary>
    public enum PlcDataType
    {
        /// <summary>
        /// 保持型线圈
        /// </summary>
        Keep =0,
        /// <summary>
        /// 输入型线圈
        /// </summary>
        Input = 1,
        /// <summary>
        /// 输出型线圈
        /// </summary>
        Output = 2,
        /// <summary>
        /// short寄存器
        /// </summary>
        DataShort = 3,
        /// <summary>
        /// int寄存器
        /// </summary>
        DataInt=4,
        /// <summary>
        /// 标签
        /// </summary>
        Label
    }

    public enum Bland
    {
        /// <summary>
        /// 通用Modus
        /// </summary>
        Modbus =0,
        /// <summary>
        /// 松下
        /// </summary>
        Panasonic =1,
        /// <summary>
        /// 三菱
        /// </summary>
        Mitsubishi

    }

    public enum ReadMode
    {
        /// <summary>
        /// 总是连接
        /// </summary>
        Always =0,
        /// <summary>
        /// 只存在启动一周期
        /// </summary>
        OnePuls=1
    }

    public enum WriteMode
    {
        /// <summary>
        /// 切换
        /// </summary>
        Change =0,
        /// <summary>
        /// 点动
        /// </summary>
        Jog=1,
        /// <summary>
        /// 控制ON
        /// </summary>
        ON=2,
        /// <summary>
        /// 控制OFF
        /// </summary>
        OFF=3
    }

    /// <summary>
    /// 基础PLC读取项
    /// </summary>
    public class BaseReadPlcData
    {
        /// <summary>
        /// 数据类型
        /// </summary>
        public PlcDataType PlcDataType;
        /// <summary>
        /// 数据地址
        /// </summary>
        public string adr;
        /// <summary>
        /// 读取模式
        /// </summary>
        public ReadMode ReadMode;
        /// <summary>
        /// 读取值
        /// </summary>
        public int value;
        /// <summary>
        /// 通讯品牌
        /// </summary>
        public Bland CurrentBland;
    }

    /// <summary>
    /// 标签协议PLC读取项
    /// </summary>
    public class BaseReadLabelPlcData
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name;
        /// <summary>
        /// 节点
        /// </summary>
        public string Node;
        /// <summary>
        /// 标签名称
        /// </summary>
        public string ValName;
        /// <summary>
        /// 数据类型
        /// </summary>
        public PlcDataType PlcDataType;
        /// <summary>
        /// 读取值
        /// </summary>
        public long value;
        /// <summary>
        /// 小数点精度
        /// </summary>
        public int accuary;

    }


}
