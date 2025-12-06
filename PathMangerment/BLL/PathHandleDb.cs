using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace PathMangerment
{
    public class PathHandleDb : PathHandle
    {
        public override List<T> ReadXmlConfig<T>(string filePath)
        {
            List<T> addresses = new List<T>();

            //从各种来源读取 XML 数据并创建 XDocument 对象
            XDocument Doc = XDocument.Load(filePath);

            //读取所有根节点的<Address>元素
            foreach (XElement element in Doc.Root.Elements("Address"))
            {
                T t = Activator.CreateInstance<T>();
                t.GetType().GetProperty("Name").SetValue(t, element.Element("Name").Value);
                t.GetType().GetProperty("Path").SetValue(t, element.Element("Path").Value);
                t.GetType().GetProperty("Token").SetValue(t, element.Element("Token").Value);
                t.GetType().GetProperty("DateBaseName").SetValue(t, element.Element("DateBaseName").Value);

                string password = EncryAndDecryHelper.DecryptString(EncryAndDecryHelper.Key, element.Element("Password").Value);

                t.GetType().GetProperty("Password").SetValue(t, password);
                t.GetType().GetProperty("Table").SetValue(t, element.Element("Table").Value);
                addresses.Add(t);
            }

            return addresses;

        }


        public override void SaveXmlConfig<T>(string filePath, List<T> items)
        {
            XDocument doc = new XDocument(new XElement("Addresses"));

            foreach (var item in items)
            {
                string password = EncryAndDecryHelper.EncryptString(EncryAndDecryHelper.Key, item.GetType().GetProperty("Password").ToString());

                XElement AddressElement = new XElement("Address",
                new XElement("Name"), item.GetType().GetProperty("Name").GetValue(item));
                new XElement("Path", item.GetType().GetProperty("Path").GetValue(item));
                new XElement("Token", item.GetType().GetProperty("Token").GetValue(item));
                new XElement("DataBaseName", item.GetType().GetProperty("DataBaseName").GetValue(item));
                new XElement("Password", password);
                new XElement("Table", item.GetType().GetProperty("Table").GetValue(item)
                    );

                doc.Root.Add(AddressElement);
            }

            //将 XDocument 对象中的 XML 数据保存到各种目标
            doc.Save(filePath);
        }
    }
}
