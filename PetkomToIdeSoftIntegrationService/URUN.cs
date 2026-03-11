using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class URUN
    {
        public int id { get; set; }

        public string tip { get; set; }

        public string barkod { get; set; }

        public string kod { get; set; }

        public string ad { get; set; }

        public double toptan_fiyat { get; set; }

        public double perakande_fiyat { get; set; }

        public double birim_fiyat { get; set; }

        public int alis_kdv { get; set; }

        public int satis_kdv { get; set; }

        public bool isActive { get; set; }

        public DateTime tarih { get; set; }

        public int? magazaID_id { get; set; }

    }
}
