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
    /// XML序列化
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class XmlSerializeCtrl<T>:ISerializeCtrl<T> where T : class
    {
        /// <summary>
        /// Xml序列化
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public string Serialize(T model)
        {
            try
            {
                using (StringWriter sw = new StringWriter())
                {
                    XmlSerializer xz = new XmlSerializer(model.GetType());
                    xz.Serialize(sw, model);
                    return sw.ToString();
                }
            }
            catch(Exception ex)
            {
                throw new Exception(ex.ToString());
            }

        }

        /// <summary>
        /// Xml序列化
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public string SerializeList(List<T> models)
        {
            try
            {
                using (StringWriter sw = new StringWriter())
                {
                   // T model = Activator.CreateInstance<T>();
                    
                    XmlSerializer xz = new XmlSerializer(models.GetType());
                    xz.Serialize(sw, models);
                    return sw.ToString();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }

        }

    }
}
