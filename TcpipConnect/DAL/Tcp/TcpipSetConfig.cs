using Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public class TcpipSetConfig : IUserSetConfig<ModelConfig>
    {
        private string _path;

        public TcpipSetConfig(string path)
        {
            _path = path;
        }

        public void SetConfig(ModelConfig modelConfig, string serverIp, string serverDst)
        {

            IConfig<ModelConfig> config = new JsonConfig<ModelConfig>();
            modelConfig = modelConfig == null ? new ModelConfig() : modelConfig;
            modelConfig.Servers = modelConfig.Servers == null ? new List<ModelTcpConnectServer>() : modelConfig.Servers;
            modelConfig.ServerConnectClient.Ip = serverIp;
            var isExist = int.TryParse(serverDst, out var r);
            modelConfig.ServerConnectClient.Dst = isExist ? r : 0;
            //更简洁写法 ：
            //modelConfig.ServerConnectClient.Dst = int.TryParse(serverDst, out var port) ? port : 0;
            config.SaveConfig(modelConfig, _path);
        }
    }
}
