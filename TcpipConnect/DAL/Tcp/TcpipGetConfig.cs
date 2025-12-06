using Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public class TcpipGetConfig : IUserGetConfig<ModelConfig>
    {
        private string _path;

        public TcpipGetConfig(string path)
        {
            _path = path;
        }
        public ModelConfig GetConfig()
        {
            ModelConfig modelConfig = new ModelConfig();

            try
            {
                IConfig<ModelConfig> config = new JsonConfig<ModelConfig>();
                modelConfig = config.ReadConfig(_path);
                modelConfig = modelConfig == null ? new ModelConfig() : modelConfig;
                modelConfig.Servers = modelConfig.Servers == null ? new List<ModelTcpConnectServer>() : modelConfig.Servers;
            }
            catch
            {

            }

            return modelConfig;
        }

        public string GetPath()
        {
            return _path;
        }
    }
}
