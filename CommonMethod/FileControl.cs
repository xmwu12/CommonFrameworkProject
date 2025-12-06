using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonMethod
{
    //FileInfo：用来获取文件信息的类，包括文件名、文件大小、创建时间、最后修改时间等。
    //File：用来处理文件的类，包括创建、删除、复制、移动文件等操作。
    //Directory：用来处理文件夹的类，包括创建、删除、移动文件夹等操作。
    //DirectoryInfo：用来获取文件夹信息的类，包括文件夹名、文件夹大小、创建时间、最后修改时间等。
    //FileStream：用来操作文件流的类，包括读、写、追加、复制、移动等操作。
    //StreamWriter：用来向文件写入内容的类。
    //StreamReader：用来从文件读取内容的类。
    //Path：用来处理文件路径的类，包括获取文件名、获取扩展名、获取目录名等。

    public class FileControl
    {
        #region 私有字段
        /// <summary>
        /// 文件大小单位
        /// </summary>
        private const double sizeUnit = 1024f; //每1KB=1024字节

        /// <summary>
        /// 文件夹路径
        /// </summary>
        private DirectoryInfo theFolderPath;
        #endregion

        #region 构造函数
        public FileControl() //构造函数
        {

        }
        #endregion

        #region 公共方法

        /// <summary>
        /// 文件类型结构体
        /// </summary>
        public struct ProgramFile
        {
            /// <summary>
            /// 文件名称
            /// </summary>
            public string fileName;

            /// <summary>
            /// 文件类型
            /// </summary>
            public string fileType;

            /// <summary>
            /// 文件大小
            /// </summary>
            public string fileSize;

            /// <summary>
            /// 文件创建时间
            /// </summary>
            public DateTime creatTime;

            /// <summary>
            /// 文件最后修改时间
            /// </summary>
            public DateTime lastMoidfyTime;

            /// <summary>
            /// 文件信息
            /// </summary>
            public string fileMessage;
        }

        /// <summary>
        /// 读取所有文件
        /// </summary>
        /// <param name="path"></param>
        /// <returns>返回泛型文件结构体</returns>
        public List<ProgramFile> ReadAllFileMessage(string path)
        {
            theFolderPath = new DirectoryInfo(path); //获取需要操作的文件夹路径

            List<ProgramFile> structProgram = new List<ProgramFile>(); //声明泛型文件结构体用于返回

            foreach (FileInfo newFile in theFolderPath.GetFiles()) //遍历文件夹内所有文件
            {
                ProgramFile newprogram = new ProgramFile(); //声明新的文件结构体

                string[] split = newFile.Name.Split('.'); //将文件名称拆分

                newprogram.fileName = split[0]; //文件名称
                newprogram.fileType = '.' + split[1]; //文件类型
                newprogram.fileSize = (Convert.ToDouble(newFile.Length) / sizeUnit).ToString("F3") + " KB";//文件大小
                newprogram.creatTime = newFile.CreationTime;//  文件创建事件
                newprogram.lastMoidfyTime = newFile.LastWriteTime;//文件最后修改时间
                structProgram.Add(newprogram); //将文件结构体添加到泛型文件结构体列表中
            }
            return structProgram; //返回泛型文件结构体列表
        }
        /// <summary>
        /// 创建文件
        /// </summary>
        /// <param name="path">文件路径</param>
        public void CreateFile(string path)
        {
            FileStream fs;  //声明文件流

            if (!System.IO.File.Exists(path)) //判断文件是否存在
            {
                fs = System.IO.File.Create(path); //不存在则创建文件并获取当前打开文件指针
                fs.Close(); //关闭文件
            }
        }

        /// <summary>
        /// 删除文件(路径)
        /// </summary>
        /// <param name="path">路径</param>
        public void DeleteFile(string path)
        {
            if (System.IO.File.Exists(path))//判断是否存在文件
                System.IO.File.Delete(path);//若存在则删除文件
        }

        /// <summary>
        /// 复制文件
        /// </summary>
        /// <param name="sourcePath">源文件路径</param>
        /// <param name="destPath">目标文件路径</param>
        /// <param name="overWrite">若源文件存在是否覆盖</param>
        public void CopyFilee(string sourcePath, string destPath, bool overWrite)
        {
            string destFileName = destPath.Substring(destPath.LastIndexOf("\\") + 1, destPath.Length - destPath.LastIndexOf("\\") - 1);//目标文件名
            string destPathName = destPath.Substring(0, destPath.LastIndexOf("\\"));//目标路径名
            theFolderPath = new DirectoryInfo(destPathName);//获取目标路径名
            FileInfo file = new FileInfo(sourcePath); //创建文件控制类
            if (file.Exists)
            {
                if (overWrite == false) //若目标文件存在且不允许覆盖
                {
                    foreach (FileInfo newFile in theFolderPath.GetFiles())//遍历目标路径下所有文件
                    {
                        if (newFile.Name == destFileName)
                        {
                            throw new Exception("当前文件已存在！"); //抛出异常
                        }
                    }
                }
                file.CopyTo(destPath, overWrite);//复制文件到目标路径
            }
            else
            {
                throw new Exception("源文件不存在！"); //抛出异常
            }
        }

        /// <summary>
        /// 移动文件
        /// </summary>
        /// <param name="sourcePath">源文件路径</param>
        /// <param name="destPath">目标文件路径</param>
        public void MoveToFile(string sourcePath, string destPath)
        {
            string destFileName = destPath.Substring(destPath.LastIndexOf("\\") + 1, destPath.Length - destPath.LastIndexOf("\\") - 1);//目标文件名
            string destPathName = destPath.Substring(0, destPath.LastIndexOf("\\"));//目标路径名
            theFolderPath = new DirectoryInfo(destPathName);//获取目标路径名
            FileInfo file = new FileInfo(sourcePath); //创建文件控制类

            if (file.Exists) //如果文件存在
            {
                bool destExists = false; //目标文件是否存在
                foreach (FileInfo newFile in theFolderPath.GetFiles())//遍历目标路径下所有文件
                {
                    if (newFile.Name == destFileName)
                    {
                        destExists = true;
                    }
                }
                if (!destExists)
                {
                    file.MoveTo(destPath); //移动文件到目标路径
                }
            }
            else
            {
                throw new Exception("源文件不存在！"); //抛出异常}
            }
        }

        /// <summary>
        /// 创建文件夹
        /// </summary>
        /// <param name="path">文件夹路径</param>
        public void CreateDirectory(string path)
        {
            DirectoryInfo fs;  //声明目录信息类
            if (!System.IO.Directory.Exists(path)) //判断目录是否存在
            {
                fs = System.IO.Directory.CreateDirectory(path);//不存在则创建目录
            }
        }

        /// <summary>
        /// 移动文件夹
        /// </summary>
        /// <param name="sourcePath">原文件夹路径</param>
        /// <param name="destPath">目标文件夹路径</param>
        public void MoveToDirectory(string sourcePath, string destPath)
        {
            theFolderPath = new DirectoryInfo(destPath);//定义文件夹控制路径

            string destFileName = destPath.Substring(destPath.LastIndexOf("\\") + 1, destPath.Length - destPath.LastIndexOf("\\") - 1);

            DirectoryInfo dir = new DirectoryInfo(sourcePath);//创建文件夹控制类

            if (dir.Exists) //若文件夹存在
            {
                bool destExists = false;
                foreach (DirectoryInfo newDir in theFolderPath.GetDirectories())//历遍当前文件夹判断文件夹是否存在
                {
                    if (newDir.Name == destFileName)
                    {
                        destExists = true;
                    }
                }

                if (!destExists)
                    dir.MoveTo(destPath);//移动文件夹
            }
            else
            {
                throw new Exception("当前不存在文件夹!");
            }
        }

        /// <summary>
        /// 删除文件夹(路径)
        /// </summary>
        /// <param name="path">文件夹路径</param>
        public void DeleteDirectory(string path)
        {
            string thisPath = path;//获取文件夹完整路径
            theFolderPath = new DirectoryInfo(path);//定义需要操作的文件夹路径
            if (System.IO.Directory.Exists(thisPath))//判断是否存在文件夹
            {
                foreach (FileInfo file in theFolderPath.GetFiles()) //历遍当前文件夹判断文件是否存在
                {
                    file.Delete(); //先删除文件
                }

                System.IO.Directory.Delete(thisPath);//若存在则再删除文件夹
            }
        }

        /// <summary>
        /// 文件存在判断(路径)
        /// </summary>
        /// <param name="path">路径</param>
        /// <returns></returns>
        public bool existFileInfo(string path)
        {
            FileInfo file = null;
            bool isExist = false;
            try
            {
                file = new FileInfo(path);//创建文件控制类
                isExist = file.Exists;
            }
            catch
            {
                isExist = false;
            }

            return isExist;
        }

        /// <summary>
        /// 初始化文件夹
        /// </summary>
        /// <param name="path"></param>
        public void InitDirectory(string path)
        {
            //如果存在文件夹
            if (existFileInfo(path))
            {
                //删除文件夹
                DeleteDirectory(path);
            }

            //重新创建文件
            CreateDirectory(path);
        }

        /// <summary>
        /// 流文件全部写入(行数组,文件路径,字符编码)
        /// </summary>
        /// <param name="lines">行数组</param>
        /// <param name="path">文件路径</param>
        public void FileAllWrite(string[] lines, string path, Encoding ed)
        {
            //System.IO.File.WriteAllLines(path, lines, Encoding.Unicode);

            FileStream fs = new FileStream(path, FileMode.Truncate, FileAccess.Write, FileShare.ReadWrite);
            StreamWriter sw = new StreamWriter(fs, ed);

            foreach (string line in lines)
            {
                sw.WriteLine(line);
            }

            sw.Close();
            fs.Close();

        }

        /// <summary>
        /// 流文件全部写入(行数组,文件路径,字符编码)
        /// </summary>
        /// <param name="lines">行数组</param>
        /// <param name="path">文件路径</param>
        public void FileAllWrite(string data, string path, Encoding ed)
        {
            //System.IO.File.WriteAllLines(path, lines, Encoding.Unicode);

            FileStream fs = new FileStream(path, FileMode.Truncate, FileAccess.Write, FileShare.ReadWrite);
            StreamWriter sw = new StreamWriter(fs, ed);
            sw.Write("");
            sw.Write(data);

            sw.Close();
            fs.Close();

        }

        /// <summary>
        /// 流文件全部读取(文件路径)
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <param name="fileName">文件名</param>
        /// <returns></returns>
        public string[] ReadAllLinesFile(string path, Encoding encoding)
        {
            List<string> linesTolist = new List<string>();
            string[] lines = null;
            FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            StreamReader sr = new StreamReader(fs, encoding);
            string tem = "";
            while (true)
            {
                tem = sr.ReadLine();
                if (tem == null) break;
                linesTolist.Add(tem);
            }

            sr.Close();
            fs.Close();

            lines = new string[linesTolist.Count];
            for (int i = 0; i < linesTolist.Count; i++)
            {
                lines[i] = linesTolist[i];
            }
            return lines;
        }

        /// <summary>
        /// 流文件全部读取(文件路径)
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <param name="fileName">文件名</param>
        /// <returns></returns>
        public string ReadToEndFile(string path, Encoding encoding)
        {
            FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            StreamReader sr = new StreamReader(fs, encoding);

            string readEnd = sr.ReadToEnd();

            sr.Close();
            fs.Close();

            return readEnd;
        }

        /// <summary>
        /// 流文件写入单行(行字符串,文件路径)
        /// </summary>
        /// <param name="line">行字符串</param>
        /// <param name="path">文件路径</param>
        public void fileLineWrite(string line, string path)
        {
            //System.IO.File.WriteAllLines(path, lines, Encoding.Unicode);

            FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
            StreamWriter sw = new StreamWriter(fs, Encoding.Unicode);

            //StreamWriter sw = System.IO.File.AppendText(path);

            sw.WriteLine(line);

            sw.Close();
            fs.Close();

        }

        #endregion
    }
}
