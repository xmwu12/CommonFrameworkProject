using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    public class ModelSysCutTime
    {
        public int index { get; set; }

        public DateTime Time { get; set; }

        public DateTime LastLoginConnentTime { get; set; }

        public DateTime LastBatchConnentTime { get; set; }
    }
}
