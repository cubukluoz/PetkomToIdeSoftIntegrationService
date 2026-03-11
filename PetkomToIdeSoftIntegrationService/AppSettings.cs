using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class AppSettings
    {

        public static string clientId { get { return ConfigurationManager.AppSettings["clientId"]; } }

        public static string clientSecret { get { return ConfigurationManager.AppSettings["clientSecret"]; } }

        public static string redirectUrl { get { return ConfigurationManager.AppSettings["redirectUrl"]; } }

        public static string grant_type { get { return ConfigurationManager.AppSettings["grant_type"]; } }
    }
}
