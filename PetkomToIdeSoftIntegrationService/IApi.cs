using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    interface IApi
    {
        string Get(string aut, string url);
        string Post<T>(string aut, string url, List<T> t);
        string Post(string aut, string url, object t);
        string Put<T>(string aut, string url, List<T> t);
        string Put(string aut, string url, object t);
    }
}
