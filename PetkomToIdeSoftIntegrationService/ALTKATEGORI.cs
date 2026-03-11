using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class ALTKATEGORI
    {
        public int id { get; set; }

        public string ad { get; set; }

        public string images { get; set; }

        public bool isActive { get; set; }

        public int? anakategoriID_id { get; set; }

        public int? kategoriID_id { get; set; }

    }
}
