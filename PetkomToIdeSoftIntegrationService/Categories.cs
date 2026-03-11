using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class Categories
    {
        public int id { get; set; }
        public string name { get; set; }
        public string slug { get; set; }
        public int sortOrder { get; set; }
        public int status { get; set; }
        public string distributorCode { get; set; }
        public double percent { get; set; }
        public object imageFile { get; set; }
        public object distributor { get; set; }
        public int displayShowcaseContent { get; set; }
        public object showcaseContent { get; set; }
        public int showcaseContentDisplayType { get; set; }
        public int displayShowcaseFooterContent { get; set; }
        public object showcaseFooterContent { get; set; }
        public int showcaseFooterContentDisplayType { get; set; }
        public int hasChildren { get; set; }
        public string metaKeywords { get; set; }
        public string metaDescription { get; set; }
        public string pageTitle { get; set; }
        //public object parent { get; set; }
        public Categories parent { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
    }
}
