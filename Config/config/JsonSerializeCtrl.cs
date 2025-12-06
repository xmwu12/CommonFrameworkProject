using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Xml;
using System.IO;
using Newtonsoft.Json;

namespace Config
{
    /// <summary>
    /// XML序列化
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class JsonSerializeCtrl<T>: ISerializeCtrl<T> where T : class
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
                var settings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.Auto
                };

                return JsonConvert.SerializeObject(model, settings);           
            }
            catch(Exception ex)
            {
                throw new Exception(ex.ToString());
            }

        }

        /// <summary>
        /// Xml序列化集合
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public string SerializeList(List<T> models)
        {
            try
            {
                return JsonConvert.SerializeObject(models);
  
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }

        }

    }
}
