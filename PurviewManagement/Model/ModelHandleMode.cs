using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PurviewManagement
{
    public  class ModelHandleMode
    {
        private static ModelHandleMode _instance;

        private ModelHandleMode()
        { 
        }

        public static ModelHandleMode GetInstance()
        {
            if (_instance == null)
            {
                _instance = new ModelHandleMode();
            }
            return _instance;
        }
    }
}
