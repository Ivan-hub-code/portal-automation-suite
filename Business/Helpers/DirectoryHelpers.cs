using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Helpers
{
    public class DirectoryHelpers
    {

        public static void CreateDirectoryIfNotExists(string directoryPath)
        {
            bool existsDirectory = Exists(directoryPath);
            if (existsDirectory)
            {
                Create(directoryPath);
            }
        }
        public static string BuildPath(params string[] segments) => Path.Combine(segments);
        public static bool Exists(string directoryPath) =>
            Directory.Exists(directoryPath);
        public static void Create(string directoryPath) => Directory.CreateDirectory(directoryPath);
    }
}
