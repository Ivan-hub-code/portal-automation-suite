using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Security.RSADtos
{
    public class RSAReponse : CommonResponse
    {

        [JsonProperty("publicKey")]
        public string PublicKey { get; set; }
    }
}
