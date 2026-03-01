
namespace CryptoGS.Common.Model.Dtos.RSAProviders
{
    public class KeyPairDto
    {
        public KeyPairDto(string publickey, string privatekey, string pemPrivatekey, string pemPublickey)
        {
            PublicKey = publickey;
            PrivateKey = privatekey;
            PemPrivateKey = pemPrivatekey;
            PemPublicKey = pemPrivatekey;
        }

        public string PublicKey { get; set; }
        public string PrivateKey { get; set; }
        public string PemPrivateKey { get; set; }
        public string PemPublicKey { get; set; }
    }
}
