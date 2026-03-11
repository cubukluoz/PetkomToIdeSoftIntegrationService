using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class IdeaSoftAutOperations
    {
        public Token token { get; set; }

        ApiOperations apiOp;
        public IdeaSoftAutOperations()
        {
            apiOp = new ApiOperations();
        }


        public Token GetToken(TokenPost tokenModel)
        {
            string result = apiOp.PostAut("http://camlicasupermarket.myideasoft.com/oauth/v2/token", tokenModel);
            token = JsonConvert.DeserializeObject<Token>(result);
            return token;
        }

        public Token GetToken2(TokenPost t)
        {
            string url = $"http://camlicasupermarket.myideasoft.com/oauth/v2/token?grant_type={t.grant_type}&client_id={t.client_id}&client_secret={t.client_secret}&refresh_token={t.refresh_token}";
            var result = apiOp.Get(url);
            token = JsonConvert.DeserializeObject<Token>(result);
            return token;
        }
    }
}
