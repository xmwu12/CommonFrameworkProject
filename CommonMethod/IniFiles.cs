using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CommonMethod
{
    /*
    类库名称：INI文件读写操作
    开发日期：20200504-08
    修改日期：20200504-08
    类库说明：

    IniFiles ini = new IniFiles(Application.StartupPath + @"\MyConfig.INI");//Application.StartupPath只适用于winform窗体程序
    ini.WriteValue("登入详细", "账号", "test");
    ini.WriteValue("登入详细", "密码", "password");
    if (ini.ExistFile())//验证是否存在文件，存在就读取
    label1.Text = ini.ReadValue("登入详细", "用户名");
    */

    public class IniFiles
    {
        // 这段代码确实定义了两个方法：WritePrivateProfileString和GetPrivateProfileString，这两个方法都是通过DllImport属性
        // 从系统的"kernel32"库中导入的。WritePrivateProfileString用于写入数据到INI文件，而GetPrivateProfileString用于从
        // INI文件中读取数据。在后续实现INI文件的操作时，只需要传入这两个方法所需要的参数即可，不需要再为这两个方法编写
        // 具体的实现代码，因为它们已经在外部的系统库中定义好了实现方式。

        //声明API函数
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        /// <summary>
        /// 构造方法
        /// </summary>
        public IniFiles()
        {

        }

        /// <summary>
        /// 写入ini文件 
        /// </summary>
        /// <param name="section">项目名称(如 [TypeName] )</param>   不用加[]，因为默认节点名称就是自带[]的
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <param name="iniPath">文件路径</param>
        public void WriteValue(string section, string key, string value, string iniPath)   //结果是这样的:  [[测试1]] \n 测试 = 1
        {
            WritePrivateProfileString(section, key, value, iniPath);
        }
        //    案例：
        //   string filepath = "C:\\Users\\Administrator\\Desktop\\测试\\测试数据\\" + "text3.ini";
        //   IniFiles ini = new IniFiles();

        //   if (!File.Exists(filepath))
        //   {
        //      File.Create(filepath).Close(); //如果文件不存在，创建了之后需要Close（）关闭文件流，否则会因为文件被占用而失败
        //    }
        //   ini.WriteValue("测试1", "测试", "1", filepath);  //结果是这样的:  [测试1] \n 测试 = 1



        /// <summary>
        /// 读取ini文件
        /// </summary>
        /// <param name="section">项目名称(如 [TypeName] )</param>
        /// <param name="key">键</param>
        /// <param name="iniPath">文件路径</param>
        /// <returns></returns>
        public string ReadValue(string section, string key, string iniPath)
        {
            StringBuilder temp = new StringBuilder(500); //定义字符串缓冲区
            int i = GetPrivateProfileString(section, key, "", temp, 500, iniPath); //读取INI文件,第三个参数""为查不到的话默认输出值
            if (i > 0)
            {
                return temp.ToString(); //返回读取到的字符串
            }
            return ""; //如果读取不到值，返回空字符串
        }

        /// <summary>
        /// 判断文件是否存在
        /// </summary>
        /// <param name="iniPath">文件路径</param>
        /// <returns></returns>
        public bool ExistFile(string iniPath)
        {
            return File.Exists(iniPath);
        }

        /// <summary>
        /// 读取INI文件全部信息
        /// </summary>
        /// <param name="inipath"></param>
        /// <returns></returns>
        public List<string> ReadAllValue(string inipath)
        {
            StreamReader sr = new StreamReader(inipath);
            List<string> listConfig = new List<string>();
            while (sr.Peek() > 0)
            {
                string str = sr.ReadLine();
                if (str.Contains("="))
                {
                    string[] split = str.Split('=');
                    listConfig.Add(split[1]);
                }
            }
            return listConfig;
        }
    }
}

