using System;

namespace PetkomToIdeSoftIntegrationService
{
    public class Token
    {
        public string access_token { get; set; }
        public int expires_in { get; set; }
        public string token_type { get; set; }
        public string scope { get; set; }
        public string refresh_token { get; set; }
        public DateTime tarih { get; set; }
        public DateTime son_kullanim_tarih { get; set; }
    }
}