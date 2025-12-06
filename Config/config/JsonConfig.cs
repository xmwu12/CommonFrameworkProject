using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Config
{
    public class JsonConfig<T> : ConfigBase<T>, IConfig<T> where T:class
    {
        public JsonConfig()
        {
            _iDeSer = new JsonDeSerializeCtrl<T>();
            _iSer = new JsonSerializeCtrl<T>();
        }


    }
}
