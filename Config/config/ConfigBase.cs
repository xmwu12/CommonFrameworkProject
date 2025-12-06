using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonMethod;


namespace Config
{
    public class ConfigBase<T>
    {
        public IDeSerializeCtrl<T> _iDeSer;
        public ISerializeCtrl<T> _iSer;

        /// <summary>
        /// 读取配置
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public T ReadConfig(string path)
        {
            T model = Activator.CreateInstance<T>();

            //实例化文件控制
            FileControl file = new FileControl();
            //读取全部数据
            string result = file.ReadToEndFile(path, Encoding.UTF8);
            try
            {
                //反序列化获取实体类
                model = _iDeSer.DeSerialize(result);
            }
            catch
            {

            }

            return model;
        }

        /// <summary>
        /// 读取配置集合
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public List<T> ReadConfigs(string path)
        {
            List<T> models = new List<T>();

            //实例化文件控制
            FileControl file = new FileControl();

            if (!file.existFileInfo(path)) return models;

            //读取全部数据
            string result = file.ReadToEndFile(path, Encoding.UTF8);
            try
            {
                //反序列化获取实体类
                models = _iDeSer.DeSerializeList(result);
            }
            catch (Exception)
            {

            }

            return models;
        }

        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="model"></param>
        /// <param name="path"></param>
        public void SaveConfig(T model, string path)
        {
            //获取序列化结果
            string result = _iSer.Serialize(model);
            //实例化文件控制
            FileControl file = new FileControl();
            //写入所有数据到XML
            file.FileAllWrite(result, path, Encoding.UTF8);
        }

        /// <summary>
        /// 保存配置集合
        /// </summary>
        /// <param name="models"></param>
        /// <param name="path"></param>
        public void SaveConfigs(List<T> models, string path)
        {
            //获取序列化结果
            string result = _iSer.SerializeList(models);
            //实例化文件控制
            FileControl file = new FileControl();
            //写入所有数据到XML
            file.FileAllWrite(result, path, Encoding.UTF8);
        }
    }
}
