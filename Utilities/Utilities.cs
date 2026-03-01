using JWT;
using JWT.Algorithms;
using JWT.Serializers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Utilities
{
    public class Utilities
    {
        public Utilities() { }

        public static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);


        private const string secret = "GQDstcKsx0NHjPOuXOYg5MbeJ1XT0uFiwDVvVBrk";
        public static string GetPrivateIpClient()
        {
            string IP = HttpContext.Current.Request.UserHostAddress;
            return IP;
        }
        public static string Getnavegador()
        {
            System.Web.HttpBrowserCapabilities browser = HttpContext.Current.Request.Browser;
            string s = browser.Browser;

            return s;
        }

        public static string GenerarTokenJWT(Dictionary<string, object> values)
        {
            RijndaelManaged myRijndael = new RijndaelManaged();
            IDateTimeProvider provider = new UtcDateTimeProvider();
            var now = provider.GetNow();

            var unixEpoch = UnixEpoch;

            var days = double.Parse(ConfigurationManager.AppSettings["TokenExpDays"]); 
            var dtExp = now.AddDays(days);

            var secondsSinceEpoch = Math.Round((dtExp - unixEpoch).TotalSeconds);
            values.Add("exp", secondsSinceEpoch);

            var payload = values;

            IJwtAlgorithm algorithm = new HMACSHA256Algorithm(); 
            IJsonSerializer serializer = new JsonNetSerializer();
            IBase64UrlEncoder urlEncoder = new JwtBase64UrlEncoder(); 
            IJwtEncoder encoder = new JwtEncoder(algorithm, serializer, urlEncoder);

            string token = encoder.Encode(payload, secret);
            string Tk = Encrypt(token);
            return Tk;

        }

        public static string Encrypt(string plainText)
        {
            var keybytes = Encoding.UTF8.GetBytes("8080808080808080"); 
            var iv = Encoding.UTF8.GetBytes("8080808080808080");
            var encryoFromJavascript = EncryptStringToBytes(plainText, keybytes, iv);
            return Convert.ToBase64String(encryoFromJavascript);
        }

        private static byte[] EncryptStringToBytes(string plainText, byte[] key, byte[] iv)
        {
            // Check arguments.
            if (plainText == null || plainText.Length <= 0)
            {
                throw new ArgumentNullException("plainText");
            }
            if (key == null || key.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            if (iv == null || iv.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            byte[] encrypted;
            // Create a RijndaelManaged object             
            // with the specified key and IV.  
            using (var rijAlg = new RijndaelManaged())
            {
                rijAlg.Mode = CipherMode.CBC; 
                rijAlg.Padding = PaddingMode.PKCS7;
                rijAlg.FeedbackSize = 128;

                rijAlg.Key = key; 
                rijAlg.IV = iv;
                // Create a decrytor to perform the stream transform.  
                var encryptor = rijAlg.CreateEncryptor(rijAlg.Key, rijAlg.IV);

                // Create the streams used for encryption.
                using (var msEncrypt = new MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new StreamWriter(csEncrypt))
                        {                            //Write all data to the stream.  
                            swEncrypt.Write(plainText);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }
            // Return the encrypted bytes from the memory stream.
            return encrypted;
        }


        public static int DesincriptarToken(string token, string Param)
        {
            string R = (string.IsNullOrEmpty(token)) ? "SIN TOKEN" : token;
            string tokenD = string.Empty;
            try
            {
                tokenD = DecryptStringAES(token);

                IJsonSerializer serializer = new JsonNetSerializer();
                IDateTimeProvider provider = new UtcDateTimeProvider();
                IJwtValidator validator = new JwtValidator(serializer, provider);
                IBase64UrlEncoder urlEncoder = new JwtBase64UrlEncoder();
                IJwtDecoder decoder = new JwtDecoder(serializer, validator, urlEncoder);

                var json = decoder.Decode(tokenD, secret, verify: true);
                var values = serializer.Deserialize<Dictionary<string, object>>(json);

                int ParametroExtraido = int.Parse(values[Param].ToString());

                return ParametroExtraido;
            }
            catch (Exception e)
            {
                return 0;
            }
        }
        public static string DesincriptarTokenString(string token, string Param) 
        { 
            string Tokenfill = (string.IsNullOrEmpty(token)) ? "SIN TOKEN" : token; 
 
            try 
            { 
                if (Tokenfill != "SIN TOKEN") 
                { 
                    string tokenD = DecryptStringAES(token); 
 
                    IJsonSerializer serializer = new JsonNetSerializer(); 
                    IDateTimeProvider provider = new UtcDateTimeProvider(); 
                    IJwtValidator validator = new JwtValidator(serializer, provider); 
                    IBase64UrlEncoder urlEncoder = new JwtBase64UrlEncoder(); 

                    IJwtDecoder decoder = new JwtDecoder(serializer, validator, urlEncoder); 
 
                    var json = decoder.Decode(tokenD, secret, verify: true); 
                    var values = serializer.Deserialize<Dictionary<string, object>>(json); 
 
                    string ParametroExtraido = values[Param].ToString(); 
 
                    return ParametroExtraido; 
                }else 
                { 
                    return ""; 
                } 
            } 
            catch (Exception e) 
            { 
  
                return ""; 
            } 
        }
        public static string DecryptStringAES(string plainText)
        {
            try
            {
                plainText = plainText == null ? string.Empty : plainText; var keybytes = Encoding.UTF8.GetBytes("8080808080808080");
                var iv = Encoding.UTF8.GetBytes("8080808080808080");
                plainText = plainText.Replace(' ', '+');
                var encrypted = Convert.FromBase64String(plainText);
                var decriptedFromJavascript = DecryptStringFromBytes1(encrypted, keybytes, iv);
                return string.Format(decriptedFromJavascript);
            }
            catch (System.FormatException)
            {
                return plainText;
            }
        }


        private static string DecryptStringFromBytes1(byte[] cipherText, byte[] key, byte[] iv)
        {
            // Check arguments.
            if (cipherText == null || cipherText.Length <= 0)
            {
                throw new ArgumentNullException("cipherText");
            }
            if (key == null || key.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            if (iv == null || iv.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            // Declare the string used to hold             
            // the decrypted text. 
            string plaintext = null;
            // Create an RijndaelManaged object             
            // with the specified key and IV. 
            using (var rijAlg = new RijndaelManaged())
            {
                //Settings
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7; 
                rijAlg.FeedbackSize = 128;
                rijAlg.Key = key;
                rijAlg.IV = iv;
                // Create a decrytor to perform the stream transform.
                var decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);
                try
                {                    // Create the streams used for decryption. 
                    using (var msDecrypt = new MemoryStream(cipherText))
                    {
                        using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {
                            using (var srDecrypt = new StreamReader(csDecrypt))
                            {                                
                                // Read the decrypted bytes from the decrypting stream 
                                // and place them in a string.
                                plaintext = srDecrypt.ReadToEnd();
                            }
                        }
                    }
                }
                catch
                {
                    plaintext = "keyError";
                }
            }
            return plaintext;
        }
    }
}
