using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diplom.Services
{
    public class ConfigurationService
    {
        private static ConfigurationService _instance = new ConfigurationService();
        public static ConfigurationService Instance => _instance;

        private ConfigurationService()
        {
            ConnectionStringPath = ConfigurationManager.ConnectionStrings["ConnectionStringPath"].ConnectionString;
        }

        public string ConnectionStringPath { get; set; }
    }
}
