using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    public  class MasterFactory
    {
        public static IMasterFactory Create(string name)
        {
            switch (name)
            {
                case "ModbusTcp":
                    return (new ModbusTcp());
                default:
                    return (new ModbusTcp());
            }
        }
    }
}
