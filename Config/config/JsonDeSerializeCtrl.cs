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
    public class JsonDeSerializeCtrl<T>:IDeSerializeCtrl<T> where T : class
    {
        /// <summary>
        /// json反序列化
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public T DeSerialize(string data) 
        {
            var settings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto
            };

            try
            {
                using (StringReader sr = new StringReader(data))
                {
                    T model = Activator.CreateInstance<T>();
                    return JsonConvert.DeserializeObject<T>(data, settings);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }

        }

        /// <summary>
        /// json反序列化集合
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public  List<T> DeSerializeList( string data)
        {
            try
            {
                var settings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.Auto
                };

                using (StringReader sr = new StringReader(data))
                {
                    List<T> models = new List<T>();
                    return JsonConvert.DeserializeObject<List<T>>(data, settings);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }

        }
    }
}
