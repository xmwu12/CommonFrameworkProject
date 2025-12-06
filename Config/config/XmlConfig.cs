using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Xml;
using System.IO;

namespace Config
{
    /// <summary>
    /// xml配置
    /// </summary>
    public class XmlConfig<T>: ConfigBase<T>, IConfig<T> where T:class
    {
        public XmlConfig()
        {
            _iDeSer = new XmlDeSerializeCtrl<T>();
            _iSer = new XmlSerializeCtrl<T>();
        }
    }
}
