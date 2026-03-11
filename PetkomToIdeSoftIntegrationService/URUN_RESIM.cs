using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class URUN_RESIM
    {
        public int id { get; set; }

        public string url { get; set; }

        public byte[] image { get; set; }

        public bool isActive { get; set; }

        public int? urunID_id { get; set; }

    }

}
