using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PathMangerment
{
    public interface IPathHandle
    {
        /// <summary>
        /// 将一组模型对象下载到指定的路径
        /// </summary>
        /// <typeparam name="T">任何类型的对象列表</typeparam>
        /// <param name="models">要下载的模型对象列表</param>
        /// <param name="path">模型将被保存的路径</param>
        void DownLoadPaths<T>(List<T> models, string path);
        //这个方法用于将一组模型对象下载到指定的路径。
        //方法接收两个参数：一个List<t> 类型的models，表示要下载的模型对象列表；一个string类型的path，表示模型将被保存的路径。
        //T是一个泛型参数，这意味着它可以接受任何类型的对象列表，只要在实现这个接口时定义了具体类型。

        /// <summary>
        /// 根据提供的令牌和路径获取某个对象的路径
        /// </summary>
        /// <typeparam name="T">任何类型的对象</typeparam>
        /// <param name="token">用于验证或识别特定对象的令牌</param>
        /// <param name="path">基础路径或者上下文路径</param>
        /// <returns></returns>
        string GetPath<T>(string token, string path);
        //这个方法用于根据提供的令牌和路径获取某个对象的路径。
        //方法接收两个参数：一个string类型的token，可能是用于验证或识别特定对象的令牌；另一个string类型的path，表示基础路径或者上下文路径。
        //返回值是一个string类型，即某个对象的具体路径。
        //同样，T是一个泛型参数，虽然在这个方法定义中没有直接使用T，但是泛型在这里表明这个方法与特定类型的对象相关，通常T会在实现或文档中提供具体的使用场景。


        /// <summary>
        /// 从指定的路径上传一组对象
        /// </summary>
        /// <typeparam name="T">任何类型的对象</typeparam>
        /// <param name="path">对象文件所在地的路径</param>
        /// <returns></returns>
        List<T> UploadPaths<T>(string path);
        //这个方法用于从指定的路径上传一组对象。
        //方法接收一个string类型的path参数，表示对象文件所在地的路径。
        //返回值是一个List<t> 类型，即上传的对象列表。
        //T是一个泛型参数，表示列表中对象的具体类型。


        /// <summary>
        /// 上传某个路径的配置信息
        /// </summary>
        /// <typeparam name="T">上传的配置对象</typeparam>
        /// <returns></returns>
        T UpLoadPathConfig<T>();
        //这个方法用于上传某个路径的配置信息。
        //方法没有参数，直接上传配置信息。
        //返回值是一个T类型的对象，即上传的配置对象。
        //T是一个泛型参数，表示配置对象的具体类型。这可能是某种配置类的实例，比如路径权限、文件格式等。

    }
}
