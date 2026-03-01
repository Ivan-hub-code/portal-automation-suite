using System;
using System.IO;
using System.Security.Cryptography;


namespace CryptoGS.Common.Helpers
{
    public static class RSAHelpers
    {

        public static string GetPublicKeyXml(this RSACryptoServiceProvider rsaProvider) => rsaProvider.ToXmlString(false);
        public static string GetPrivateKeyXml(this RSACryptoServiceProvider rsaProvider) =>
            rsaProvider.ToXmlString(true);
        public static string ExportPublicKeyToPEM(this RSACryptoServiceProvider csp)
        {
            var parameters = csp.ExportParameters(false); using (MemoryStream stream = new MemoryStream())
            {
                BinaryWriter writer = new BinaryWriter(stream);
                writer.Write((byte)0x30); // SEQUENCE
                using (MemoryStream innerStream = new MemoryStream())
                {
                    BinaryWriter innerWriter = new BinaryWriter(innerStream);
                    innerWriter.Write((byte)0x30); // SEQUENCE
                    EncodeLength(innerWriter, 13);
                    innerWriter.Write((byte)0x06); // OBJECT IDENTIFIER
                    byte[] rsaEncryptionOid = new byte[] { 0x2a, 0x86, 0x48, 0x86, 0xf7, 0x0d, 0x01, 0x01, 0x01 };
                    EncodeLength(innerWriter, rsaEncryptionOid.Length); innerWriter.Write(rsaEncryptionOid);
                    innerWriter.Write((byte)0x05); // NULL                    EncodeLength(innerWriter, 0);
                    innerWriter.Write((byte)0x03); // BIT STRING
                    using (MemoryStream bitStringStream = new MemoryStream())
                    {
                        BinaryWriter bitStringWriter = new BinaryWriter(bitStringStream);
                        bitStringWriter.Write((byte)0x00); bitStringWriter.Write((byte)0x30); // SEQUENCE
                        using (MemoryStream paramsStream = new MemoryStream())
                        {
                            BinaryWriter paramsWriter = new BinaryWriter(paramsStream);
                            EncodeIntegerBigEndian(paramsWriter, parameters.Modulus); // Modulus
                            EncodeIntegerBigEndian(paramsWriter, parameters.Exponent); // Exponent
                            int paramsLength = (int)paramsStream.Length;
                            EncodeLength(bitStringWriter, paramsLength);
                            bitStringWriter.Write(paramsStream.GetBuffer(), 0, paramsLength);
                        }
                        int bitStringLength = (int)bitStringStream.Length;
                        EncodeLength(innerWriter, bitStringLength); innerWriter.Write(bitStringStream.GetBuffer(), 0, bitStringLength);
                    }
                    int length = (int)innerStream.Length;
                    EncodeLength(writer, length); writer.Write(innerStream.GetBuffer(), 0, length);
                }
                char[] base64 = Convert.ToBase64String(stream.GetBuffer(), 0, (int)stream.Length).ToCharArray();
                TextWriter textWriter = default;
                try
                {
                    textWriter = new StringWriter();
                    textWriter.WriteLine("-----BEGIN PUBLIC KEY-----");
                    for (int i = 0; i < base64.Length; i += 64)
                    {
                        textWriter.WriteLine(base64, i, Math.Min(64, base64.Length - i));
                    }
                    textWriter.WriteLine("-----END PUBLIC KEY-----");
                    textWriter.Flush();

                    return textWriter.ToString();
                }
                catch (Exception)
                {
                    return string.Empty;
                }
                finally
                {
                    textWriter.Close();
                    textWriter.Dispose();
                }
            }
        }

        public static string ExportPrivateKeyToPEM(this RSACryptoServiceProvider csp)
        {
            if (csp.PublicOnly)
            {
                throw new ArgumentException("CSP no contiene una llave privada", nameof(csp));
            }
            RSAParameters parameters = csp.ExportParameters(true);
            using (MemoryStream stream = new MemoryStream())
            {
                BinaryWriter writer = new BinaryWriter(stream);
                writer.Write((byte)0x30);
                using (MemoryStream innerStream = new MemoryStream())
                {
                    BinaryWriter innerWriter = new BinaryWriter(innerStream);
                    EncodeIntegerBigEndian(innerWriter, new byte[] { 0x00 });
                    EncodeIntegerBigEndian(innerWriter, parameters.Modulus); EncodeIntegerBigEndian(innerWriter, parameters.Exponent);
                    EncodeIntegerBigEndian(innerWriter, parameters.D); EncodeIntegerBigEndian(innerWriter, parameters.P);
                    EncodeIntegerBigEndian(innerWriter, parameters.Q); EncodeIntegerBigEndian(innerWriter, parameters.DP);
                    EncodeIntegerBigEndian(innerWriter, parameters.DQ); EncodeIntegerBigEndian(innerWriter, parameters.InverseQ);
                    int length = (int)innerStream.Length;
                    EncodeLength(writer, length);
                    writer.Write(innerStream.GetBuffer(), 0, length);
                }
                var base64 = Convert.ToBase64String(stream.GetBuffer(), 0, (int)stream.Length).ToCharArray(); TextWriter outputStream = default;
                try
                {
                    outputStream = new StringWriter();
                    outputStream.WriteLine("-----BEGIN RSA PRIVATE KEY-----");
                    for (int i = 0; i < base64.Length; i += 64)
                    {
                        outputStream.WriteLine(base64, i, Math.Min(64, base64.Length - i));
                    }
                    outputStream.WriteLine("-----END RSA PRIVATE KEY-----"); outputStream.Flush();
                    return outputStream.ToString();
                }
                catch (Exception)
                {
                    return string.Empty;
                }
                finally
                {
                    outputStream?.Close();
                    outputStream?.Dispose();
                }
            }
        }



        private static void EncodeLength(BinaryWriter stream, int length)
        {
            if (length < 0) throw new ArgumentOutOfRangeException("length", "Length must be non-negative"); if (length < 0x80)
            {
                stream.Write((byte)length);
            }
            else
            {
                int temp = length;
                int bytesRequired = 0;
                while (temp > 0)
                {
                    temp >>= 8; bytesRequired++;
                }
                stream.Write((byte)(bytesRequired | 0x80));
                for (int i = bytesRequired - 1; i >= 0; i--)
                {
                    stream.Write((byte)(length >> (8 * i) & 0xff));
                }
            }
        }



        private static void EncodeIntegerBigEndian(BinaryWriter stream, byte[] value, bool forceUnsigned = true)
        {
            stream.Write((byte)0x02);
            int prefixZeros = 0;
            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] != 0)
                {
                    break;
                }

                prefixZeros++;
            }
            if (value.Length - prefixZeros == 0)
            {
                EncodeLength(stream, 1);
                stream.Write((byte)0);
            }
            else
            {
                if (forceUnsigned && value[prefixZeros] > 0x7f)
                {
                    EncodeLength(stream, value.Length - prefixZeros + 1);
                    stream.Write((byte)0);
                }
                else
                {
                    EncodeLength(stream, value.Length - prefixZeros);
                }
                for (int i = prefixZeros; i < value.Length; i++)
                {
                    stream.Write(value[i]);
                }
            }
        }

    }
}
