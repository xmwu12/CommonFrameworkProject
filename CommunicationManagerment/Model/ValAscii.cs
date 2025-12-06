using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    public class ValAscii : ValBase
    {
        /// <summary>
        /// 调用命令/请求报文
        /// </summary>
        public string Call { get; set; }

        /// <summary>
        /// 解析规则/格式定义
        /// </summary>
        public string Rule { get; set; }

        /// <summary>
        /// 解析结果集
        /// </summary>
        public List<string> Results;

        // 设置命令(Call) - 定义要发送什么

        //设置规则(Rule) - 定义如何解析响应

        //执行通信 - 发送命令并接收响应

        //解析数据 - 根据规则提取数据到 Results

        //使用结果 - 从 Results 列表中获取具体数值

        //这种设计很适合处理ASCII协议的设备通信，特别是那些返回多个数据值的仪器仪表。

    }
}
