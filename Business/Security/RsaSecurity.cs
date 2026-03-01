using Business.Helpers;
using CryptoGS.Common;
using CryptoGS.Common.Model.Dtos.RSAProviders;
using Entity.Security.RSADtos;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System;
using System.Configuration;
using System.IO;
using System.Security.Cryptography;


namespace Business.Security
{
    public class RsaSecurity : IDisposable
    {
        #region Fields        
        private readonly RSACrypto _rsaCrypto;
        #endregion
        #region Constructors       
        public RsaSecurity()
        {
            _rsaCrypto = new RSACrypto();
        }


        public RSAReponse GetPublicKey()
        {
            RSAReponse rsaReponse = new RSAReponse();
            try
            {
                string directoryPath = GetSettingsDirectory();
                KeyPairDto keyPairDto = GetKeyPair(directoryPath);
                rsaReponse.PublicKey = keyPairDto.PemPublicKey;
                rsaReponse.Status = "OK_PK_200"; rsaReponse.SetMessage("10200_Ok", "Llave obtenida correctamente");
            }
            catch (Exception)
            {
                rsaReponse.Status = "ERROR_PK_999";
                rsaReponse.SetError("10499_Bad_Request", "Ha ocurrido un error al obtener la llave publica");
            }
            return rsaReponse;
        }

        KeyPairDto GetKeyPair(string directoryPath)
        {
            string publicPemfilePath = DirectoryHelpers.BuildPath(directoryPath, "pub.pem");
            string privateXmlfilePath = DirectoryHelpers.BuildPath(directoryPath, "priv.xml");
            bool existSettings = FileHelpers.Exists(publicPemfilePath) && FileHelpers.Exists(privateXmlfilePath);
            if (existSettings)
            {
                string publicPemContent = FileHelpers.ReadText(publicPemfilePath);
                string privateXmlContent = FileHelpers.ReadText(privateXmlfilePath);
                return new KeyPairDto(string.Empty, privateXmlContent, string.Empty, publicPemContent);
            }
            KeyPairDto keyPairDto = _rsaCrypto.CreateKeyPair();
            if (!existSettings)
            {
                string publicXmlfilePath = DirectoryHelpers.BuildPath(directoryPath, "pub.xml");
                string privatePemfilePath = DirectoryHelpers.BuildPath(directoryPath, "priv.pem");
                FileHelpers.Write(publicPemfilePath, keyPairDto.PemPublicKey);
                FileHelpers.Write(privatePemfilePath, keyPairDto.PemPrivateKey);
                FileHelpers.Write(publicXmlfilePath, keyPairDto.PublicKey);
                FileHelpers.Write(privateXmlfilePath, keyPairDto.PrivateKey);
            }
            return keyPairDto;
        }
        public void LoadPrivateKey()
        {
            string privateKey = GetPrivateKey();
            _rsaCrypto.LoadPrivateKeyFromXml(privateKey);
        }
        public void LoadPublicKey()
        {
            string publicteKey = GetPubKey();
            _rsaCrypto.LoadPublicKeyFromXml(publicteKey);
        }

        public DecryptedResponse DecryptText(DecryptedRequest model)
        {
            DecryptedResponse response = new DecryptedResponse();
            try
            {
                response.DecryptedText = _rsaCrypto.Decrypt(model.EncryptedText);
                response.Status = "OK_DT_200";
                response.SetMessage("10200_Ok", "Texto decifrado correctamente");
            }
            catch (Exception ex)
            {
                response.Status = "ERROR_DT_999";
                response.SetError("10499_Bad_Request", "Ha ocurrido un error al decifrar el texto");
                response.SetError("99999_Bad_Request", ex.Message);
            }
            return response;
        }
        public DecryptedResponse Encripted(DecryptedRequest model)
        {
            DecryptedResponse response = new DecryptedResponse(); try
            {
                response.DecryptedText = _rsaCrypto.Encrypt(model.EncryptedText);
                response.Status = "OK_DT_200"; response.SetMessage("10200_Ok", "Texto Encriptado correctamente");
            }
            catch (Exception ex)
            {
                response.Status = "ERROR_DT_999";
                response.SetError("10499_Bad_Request", "Ha ocurrido un error al decifrar el texto"); response.SetError("99999_Bad_Request", ex.Message);
            }
            return response;
        }
        public static RSACryptoServiceProvider ImportPrivateKey(string pem)
        {
            PemReader pr = new PemReader(new StringReader(pem));
            AsymmetricCipherKeyPair KeyPair = (AsymmetricCipherKeyPair)pr.ReadObject();
            RSAParameters rsaParams = DotNetUtilities.ToRSAParameters((RsaPrivateCrtKeyParameters)KeyPair.Private);
            RSACryptoServiceProvider csp = new RSACryptoServiceProvider();// cspParams);
            csp.ImportParameters(rsaParams); return csp;
        }
        public static RSACryptoServiceProvider ImportPublicKey(string pem)
        {
            PemReader pr = new PemReader(new StringReader(pem));
            AsymmetricKeyParameter publicKey = (AsymmetricKeyParameter)pr.ReadObject();
            RSAParameters rsaParams = DotNetUtilities.ToRSAParameters((RsaKeyParameters)publicKey);
            RSACryptoServiceProvider csp = new RSACryptoServiceProvider();// cspParams);
            csp.ImportParameters(rsaParams);
            return csp;
        }


        string GetSettingsDirectory()
        {
            string rsaDirectoryPath = ConfigurationManager.AppSettings["RSAPath"];
            DirectoryHelpers.CreateDirectoryIfNotExists(rsaDirectoryPath);
            return rsaDirectoryPath;
            //return DirectoryHelpers.BuildPath(rsaDirectoryPath, "rsaSettings.json");
        }
        string GetPubKey()
        {
            string directoryPath = GetSettingsDirectory(); string privateXmlfilePath = DirectoryHelpers.BuildPath(directoryPath, "pub.xml");
            return FileHelpers.ReadText(privateXmlfilePath);
        }
        string GetPrivateKey()
        {
            string directoryPath = GetSettingsDirectory(); string privateXmlfilePath = DirectoryHelpers.BuildPath(directoryPath, "priv.xml");
            return FileHelpers.ReadText(privateXmlfilePath);
        }

        public void Dispose()
        {
            _rsaCrypto?.Dispose();
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}
