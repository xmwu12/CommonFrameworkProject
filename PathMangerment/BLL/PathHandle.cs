using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using CommonMethod;

namespace PathMangerment
{
    public class PathHandle : IPathHandle
    {
        public PathHandle()
        {

        }

        /// <summary>
        /// 下载路径集合
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="models"></param>
        /// <param name="path"></param>
        public void DownLoadPaths<T>(List<T> models, string path)
        {
            //实例化文件控制类
            FileControl file = new FileControl();

            //判断文件是否存在，如果不存在则创建
            if (!file.existFileInfo(path))
            {
                file.CreateFile(path);
            }

            //保存XML文件
            SaveXmlConfig<T>(path, models);
        }


        /// <summary>
        /// 上传路径配置
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public T UpLoadPathConfig<T>()
        {
            //定义路径的地址，这边可以根据实际情况进行修改
            string path = Application.StartupPath + "\\Path.xml";

            //生成文件
            FileControl file = new FileControl();

            //如果文件不存在，则生成文件
            if (!file.existFileInfo(path))
            {
                file.CreateFile(path);
            }

            //创建集合用来接受路径配置信息
            List<T> addresses = new List<T>();

            //根据路径创建一个新XDocument文件
            XDocument doc = XDocument.Load(path);

            //遍历读取所有的<Address>元素
            foreach (XElement element in doc.Root.Elements("Address"))
            {
                T t = Activator.CreateInstance<T>();
                t.GetType().GetProperty("Name").SetValue(t, element.Element("Name").Value);
                t.GetType().GetProperty("Path").SetValue(t, element.Element("Path").Value);
                t.GetType().GetProperty("Token").SetValue(t, element.Element("Token").Value);
                addresses .Add(t);
            }

            //返回第一个地址信息
            return addresses[0];
        }


        /// <summary>
        /// 根据令牌获取路径
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="token"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public string GetPath<T>(string token, string path)
        {
            //根据令牌获取路径中的XML信息
            var xml = UploadPaths<T>(path).Find(s => s.GetType().GetProperty("Token").GetValue(s).ToString() == token);
            var pathStr = xml.GetType().GetProperty("Path").GetValue(xml);
            return pathStr.ToString();
        }

        /// <summary>
        /// 上载路径集合
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="path"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public List<T> UploadPaths<T>(string path)
        {
            FileControl file = new FileControl();

            if (!file.existFileInfo(path))
            {
                file.CreateFile(path);
            }

            return ReadXmlConfig<T>(path);
        }

        /// <summary>
        /// 读取Xlm文件的配置内容
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public virtual List<T> ReadXmlConfig<T>(string filePath)
        {
            List<T> addresses = new List<T>();

            XDocument doc = XDocument.Load(filePath);

            //读取所有的<Address>元素
            foreach (XElement element in doc.Root.Elements("Address"))
            {
                T t = Activator.CreateInstance<T>();
                t.GetType().GetProperty("Name").SetValue(t, element.Element("Name").Value);
                t.GetType().GetProperty("Path").SetValue(t, element.Element("Path").Value);
                t.GetType().GetProperty("Token").SetValue(t, element.Element("Token").Value);
                addresses.Add(t);
            }

            return addresses;
        }

        /// <summary>
        /// 保存Xlm文件的配置内容
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <param name="items"></param>
        public virtual void SaveXmlConfig<T>(string filePath, List<T> items)
        {
            //创建一个新的XML文档
            XDocument doc = new XDocument(new XElement("Addresses"));

            //将每个地址信息添加到XML文档中
            foreach (var item in items)
            {
                XElement addressElement = new XElement("Address",
                    new XElement("Name", item.GetType().GetProperty("Name").GetValue(item)),
                    new XElement("Path", item.GetType().GetProperty("Path").GetValue(item)),
                    new XElement("Token", item.GetType().GetProperty("Token").GetValue(item))
                    );

                doc.Root.Add(addressElement);
            }

            doc.Save(filePath);
        }
    }
}
