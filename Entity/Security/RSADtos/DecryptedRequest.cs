using Newtonsoft.Json;


namespace Entity.Security.RSADtos
{
    public class DecryptedRequest
    {
        [JsonProperty("encryptedText")]
        public string EncryptedText { get; set; }
    }
}
