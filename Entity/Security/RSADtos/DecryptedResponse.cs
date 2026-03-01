using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Security.RSADtos
{
    public class DecryptedResponse : CommonResponse
    {
        public string DecryptedText { get; set; }

    }
}
