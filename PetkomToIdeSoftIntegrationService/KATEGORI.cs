using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class KATEGORI
    {
        public int id { get; set; }

        public string adi { get; set; }

        public string images { get; set; }

        public bool isActive { get; set; }

        public int? anakategoriID_id { get; set; }

    }
}
