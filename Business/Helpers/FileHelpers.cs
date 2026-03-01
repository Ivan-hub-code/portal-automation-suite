using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Helpers
{
    public class FileHelpers
    {

        public static bool Exists(string filePath) => File.Exists(filePath);
        public static void Write(string filePath, string keyPairSettings, Encoding encoding = null) =>
            File.WriteAllText(filePath, keyPairSettings, encoding ?? Encoding.UTF8);
        internal static string ReadText(string filePath, Encoding encoding = null)
        {
            bool existFile = Exists(filePath);
            return existFile ? File.ReadAllText(filePath, encoding ?? Encoding.UTF8) : string.Empty;
        }
    }
}
