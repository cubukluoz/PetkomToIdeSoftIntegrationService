using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class KATEGORILIST
    {
        public int id { get; set; }

        public string anakategoriAD { get; set; }

        public string kategoriAD { get; set; }

        public string altkategoriAD { get; set; }

        public bool isActive { get; set; }

        public int? altkategoriID_id { get; set; }

        public int? anakategoriID_id { get; set; }

        public int? kategoriID_id { get; set; }

        public int? urunID_id { get; set; }

    }
}
