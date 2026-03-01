using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class DetailsResponse
    {
        #region Constructors       
        public DetailsResponse() { }
        public DetailsResponse(string code, string description)
        {
            Code = code;
            Description = description;
        }
        #endregion
        #region Properties     
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("description")] public string Description { get; set; }
        #endregion   
    }
}
