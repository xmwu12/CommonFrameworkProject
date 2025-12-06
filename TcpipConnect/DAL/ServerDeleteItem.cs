using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public class ServerDeleteItem : IDeleteItem
    {
        public ModelErr Delete()
        {
            ModelErr err = new ModelErr();
            try
            {
                err.isErr = false;
                return err;
            }
            catch (Exception ex)
            {
                err.Msg = ex.Message;
                err.isErr = true;
                return err;
            }
        }
    }
}
