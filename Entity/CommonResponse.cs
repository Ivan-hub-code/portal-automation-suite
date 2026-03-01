using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class CommonResponse
    {
        #region Properties 
        [JsonIgnore]
        bool HasErrors { get; set; }

        [JsonProperty("isValid")]
        public bool IsValid { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("details")]
        public List<DetailsResponse> Details { get; set; } = new List<DetailsResponse>();
        #endregion

        public void SetError(string code, string error)
        {
            DetailsResponse detailsResponse = new DetailsResponse(code, error);

            Details.Add(detailsResponse);

            if (!HasErrors)
            {
                HasErrors = true;
            }
        }

        public void SetMessage(string code, string message)
        {
            DetailsResponse detailsResponse = new DetailsResponse(code, message);

            Details.Add(detailsResponse);

            IsValid = !HasErrors;
        }
    }
}
