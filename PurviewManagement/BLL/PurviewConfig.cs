using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Config;
using CommonMethod;
using System.Reflection;
using System.IO;
using System.Security.Cryptography;

namespace PurviewManagement
{
    /// <summary>
    /// 权限配置类
    /// </summary>
    public class PurviewConfig
    {
        private static PurviewConfig _instance;

        private PurviewConfig()
        {
        }

        public static PurviewConfig GetInstance()
        {
            if (_instance == null)
            {
                _instance = new PurviewConfig();
            }
            return _instance;
        }

        /// <summary>
        /// 密钥
        /// </summary>
        public string Key { get; } = "sGZr3JZ5sR8yB2L7vF4wX9aP0Dk6HnQb";

        /// <summary>
        /// 保存权限配置
        /// </summary>
        /// <param name="models"></param>
        /// <param name="path"></param>
        public void Save(List<ModelPurView> models, string path)
        {
            //实例化配置接口
            IConfig<ModelPurView> iConfig = new JsonConfig<ModelPurView>();
            //实例化文件夹
            FileControl file = new FileControl();
            if (!file.existFileInfo(path))
            {
                file.CreateFile(path);
            }
            //保存配置
            iConfig.SaveConfigs(models, path);
        }

        /// <summary>
        /// 读取权限配置
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public List<ModelPurView> Read(string path)
        {
            //实例化配置接口
            IConfig<ModelPurView> iConfig = new JsonConfig<ModelPurView>();
            //实例化文件夹
            FileControl file = new FileControl();
            if (!file.existFileInfo(path))
            {
                file.CreateFile(path);
            }
            //读取配置
            return iConfig.ReadConfigs(path);
        }

        /// <summary>
        /// 加密密码
        /// </summary>
        /// <param name="key">密钥</param>
        /// <param name="plainText"></param>
        /// <returns></returns>
        public string EncryptString(string key, string plainText)
        {
            byte[] iv = new byte[16];
            byte[] array;

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = iv;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                        {
                            streamWriter.Write(plainText);
                        }

                        array = memoryStream.ToArray();
                    }
                }
            }

            return Convert.ToBase64String(array);
        }

        /// <summary>
        /// 解密密码
        /// </summary>
        /// <param name="key"></param>
        /// <param name="cipherText"></param>
        /// <returns></returns>
        public string DecryptString(string key, string cipherText)
        {
            byte[] iv = new byte[16];
            byte[] buffer;
            try
            {
                buffer = Convert.FromBase64String(cipherText);


                using (Aes aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(key);
                    aes.IV = iv;
                    ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                    using (MemoryStream memoryStream = new MemoryStream(buffer))
                    {
                        using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
                            {
                                return streamReader.ReadToEnd();
                            }
                        }
                    }
                }
            }
            catch
            {
                return "";
            }
        }


    }
}
