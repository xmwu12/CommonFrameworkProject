using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    public class SalveModbusTcp :SalveBase 
    {
        public string IpAddress { get; set; }

        public int Port { get; set; }

        public int OverTime { get; set; }
    }
}
