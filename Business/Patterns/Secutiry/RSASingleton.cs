using Business.Security;
using Entity.Security.RSADtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Patterns.Secutiry
{
    sealed class RSASingleton
    {
        private readonly RsaSecurity _rsaProviderEnc;
        private static readonly RSASingleton _instance = new RSASingleton();

        #region Construcctors
        private RSASingleton()
        {
            _rsaProviderEnc = new RsaSecurity();
            _rsaProviderEnc.LoadPrivateKey();
            _rsaProviderEnc.LoadPublicKey();
        }
        #endregion

        public static RSASingleton Instance { get; } = _instance;

        public string Decrypt(string cipherText)
        {
            DecryptedRequest request = new DecryptedRequest()
            {
                EncryptedText = cipherText
            };

            DecryptedResponse response = _rsaProviderEnc.DecryptText(request);
            return response.IsValid ? response.DecryptedText : string.Empty;
        }


        public string Encript(string cipherText)
        {
            DecryptedRequest request = new DecryptedRequest()
            {
                EncryptedText = cipherText
            };
            DecryptedResponse response = _rsaProviderEnc.Encripted(request);
            return response.IsValid ? response.DecryptedText : string.Empty; ;
        }
    }
}
