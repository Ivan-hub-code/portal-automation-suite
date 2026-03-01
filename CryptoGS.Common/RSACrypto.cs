using CryptoGS.Common.Helpers;
using CryptoGS.Common.Model.Dtos.RSAProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CryptoGS.Common
{
    public class RSACrypto : IDisposable
    {
        private readonly RSACryptoServiceProvider rsaProvider;
        private readonly RSACryptoServiceProvider _rsaProviderEncrypt;
        private readonly RSAEncryptionPadding _encryptionPadding;

        public RSACrypto()
        {
            rsaProvider = new RSACryptoServiceProvider(2048);
            _rsaProviderEncrypt = new RSACryptoServiceProvider(2048);
            _encryptionPadding = RSAEncryptionPadding.OaepSHA1;
        }

        public bool PrivateKeyLoaded { get; private set; }
        public bool PublicKeyLoaded { get; private set; }

        public KeyPairDto CreateKeyPair()
        {
            KeyPairDto keyPairDto = default;
            try
            {
                string privatekey = rsaProvider.ToXmlString(true);
                string publickey = rsaProvider.ToXmlString(false);
                string pemPrivatekey = rsaProvider.ExportPrivateKeyToPEM();
                string pemPublickey = rsaProvider.ExportPublicKeyToPEM();

                keyPairDto = new KeyPairDto(publickey, privatekey, pemPrivatekey, pemPublickey);
            }
            catch
            {
            }
            return keyPairDto;
        }







        public bool LoadPrivateKeyFromXml(string privateKeyXml)
        {
            if (string.IsNullOrEmpty(privateKeyXml))
            {
                throw new ArgumentException("El parametro es inválido.", nameof(privateKeyXml));
            }
            try
            {
                rsaProvider.FromXmlString(privateKeyXml);
                PrivateKeyLoaded = true;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool LoadPublicKeyFromXml(string publicKeyXml)
        {
            if (string.IsNullOrEmpty(publicKeyXml))
            {
                throw new ArgumentException("El parametro es inválido.", nameof(publicKeyXml));
            }
            try
            {
                _rsaProviderEncrypt.FromXmlString(publicKeyXml); PublicKeyLoaded = true;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public string Encrypt(string textString)
        {
            if (string.IsNullOrEmpty(textString))
            {
                throw new ArgumentException("El parametro es inválido.", nameof(textString));
            }
            if (!PublicKeyLoaded)
            {
                throw new ApplicationException("Antes de cifrar información, debes agregar la llave publica.");
            }
            UnicodeEncoding encoding = new UnicodeEncoding();
            byte[] bytesToEncrypt = encoding.GetBytes(textString);
            byte[] encryptedBytes = _rsaProviderEncrypt.Encrypt(bytesToEncrypt, _encryptionPadding);
            return Convert.ToBase64String(encryptedBytes);
        }
        public string Decrypt(string base64Encrypted)
        {
            //string q = Security.DecriptStringRSAByBouncyCastle("MIIEuwIBADANBgkqhkiG9w0BAQEFAASCBKUwggShAgEAAoIBAQCfocyFFW4tgRsechIgzdwdbop7/bMh0cokdlf3KbwxRhD+gNg2GCZaeJtJag+X7ErMn3ZL3gWe8BN0Td/ijypGJeTLqjtYMW3ppAqgCeFePehOhrdltQPGRKRSDeh5UzinL/B5Pif6UewN208Jft9Kq2WEfqlCREfWxl3x1/IpYFkG+17ZzvfAY2IX14/eHVYDRaxAwMU/vbr1Hq1m32xE3RI8ZPFJLDrLJnmHxVHcHgrxV4v+gvd9MUzjG8rmI425th9xej/PV380CaIqOnLk4c/x+DRj8O2OQ9EVSnDogGif+4twHQbnWDE286QQZGgUSXs2a5V8ygPJux4YY2WlAgEDAoIBABqa92uDklzq2dpoWFrM+gTnwb9U8zBNobC+Y/6G9LLhAtUVeV5ZW7m+xIw8V+6nYczFPmH6VkUoAz4M+qXChwuw+3dHCeQIPPxGAcVW+uUKUWJryTueK0u2G2MCUWmN3saH/WmKW/8Np1ekjSw/z+HHO5YVHDW2C/khD6hOqFw6dV1/MJWwFdElgAGqJxir0vswZvk1PKwukZ684sc3l79yyXaS9Drri3hPiPnIr44nle/BmlUAA7yHrKYCUQN0Or8j59FGe31u0g2bHj4UAmB3/rgLZVE0HAt/K1iKg5hrsE1lKEE3/6UZ9UG1F+8fB6lwNniJiQFZ+hw94FBi5B0CgYEA6sOx3A2/PIUX/A+AKb7vLIuvoRDBheCt/zzlSErthMR97lNo6EIZnfiR2dRUvxpSVHJpwCXRVYWgHZrdpkBGjIKePhmBaiKbl5w7qlCc1jUwits/Wn4cAWOTiT0p9SP4uIwcav/OaFIY492EgV9QD9k2ATJR+0ApdM50oIBJJLMCgYEArhJOX0nvOFRqZf5ae4snN5RzoVi/01X4Uf/MFHCkWQOuayGKT6WNWAC3adi8dWzeMuBkLdqxi4xjI2QwPpEjoLxAcnBR8Lwi+0YrQmUljmzhTMZ0ef6cQ+W1Q8ThZjIBjkOALuj+oLajjc8wkxZaKkJyMzDgZDSEslHTO7XI6EcCgYEAnIJ2krPU0wNlUrUAG9SfcwfKa2CBA+seqiiY2tyeWIL+nuJF8CwRE/sL5o2N1Lw24vbxKsPg465qvmc+btWEXaxpfrurnBcSZRLScYsTOXjLBzzU5v69VkJiW34b+MKl0F1oR1U0RYwQl+kDAOo1X+YkAMw2p4AbozRNwFWGGHcCgYB0DDQ/hp964vGZVDxSXMTPuE0WOyqM4/rhVTK4Sxg7V8mcwQbfw7OQAHpGkH2jnel3QELJPHZdCEIXmCApthfAfYBMSuFLKBdSLseBmMO0SJYzLvhRVGgtQ84tLeuZdqu0LQAfRf8Vzxez33W3ZDwcLEwiIJWYIwMhi+InzoXwLwKBgCefMBTTqbBS+rc2xp1j+tskgzPnOwaJ/ozojCmQbuvnTffYU6nHKBQ5zavRU3KUPYQmhvUYd1tfswrpNn22/Ut8BNQSdNCxMVvLBw8KLCjKB/cBDbRdMs1Poq3t8aHwTnqoNyZ+tgpyCK7Fap8NSeIJvJXDUzbfrokhz83XmT/U", base64Encrypted);
            if (string.IsNullOrEmpty(base64Encrypted))
            {
                throw new ArgumentException("El parametro es inválido.", nameof(base64Encrypted));
            }
            if (!PrivateKeyLoaded)
            {
                throw new ApplicationException("Antes de descifrar información, debes agregar la llave privada.");
            }
            byte[] encrypted = Convert.FromBase64String(base64Encrypted);
            byte[] decryptedBytes = rsaProvider.Decrypt(encrypted, _encryptionPadding);
            return Encoding.UTF8.GetString(decryptedBytes);
        }

        public void Dispose()
        {
            rsaProvider?.Clear();
            rsaProvider?.Dispose();

            GC.SuppressFinalize(this);
        }
    }
}
