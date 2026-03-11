using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class URUN_DETAY
    {
        public int id { get; set; }

        public string aciklama { get; set; }

        public string ozellikler { get; set; }

        public string ozet_ozellikler { get; set; }

        public string kargo_suresi { get; set; }

        public string kargo { get; set; }

        public int? markaID_id { get; set; }

        public int? urunID_id { get; set; }

    }
}
