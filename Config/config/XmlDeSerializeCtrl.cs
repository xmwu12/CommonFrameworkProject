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
    public class XmlDeSerializeCtrl<T>:IDeSerializeCtrl<T> where T : class
    {
        /// <summary>
        /// Xml序列化
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public  T DeSerialize(string data) 
        {
            try
            {
                using (StringReader sr = new StringReader(data))
                {
                    T model = Activator.CreateInstance<T>();
                    XmlSerializer xz = new XmlSerializer(model.GetType());
                    return xz.Deserialize(sr) as T;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }

        }

        /// <summary>
        /// Xml序列化
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public List<T> DeSerializeList( string data)
        {
            try
            {
                using (StringReader sr = new StringReader(data))
                {
                    List<T> models = new List<T>();
                    XmlSerializer xz = new XmlSerializer(models.GetType());
                    return xz.Deserialize(sr) as List<T>;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }

        }
    }
}
