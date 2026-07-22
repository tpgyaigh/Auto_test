using System;
using System.IO;
using System.Linq;
namespace Auto_Test.輔助工具
{
    public class PathHelper
    {
        public static string GetParentDirectoryWithTrailingSeparator(string path)
        {
            if (string.IsNullOrEmpty(path))
                return null;
            bool isVolumePath = path.Length >= 2 &&
                               char.IsLetter(path[0]) &&
                               path[1] == ':' &&
                               (path.Length == 2 || path[2] != Path.DirectorySeparatorChar);
            if (isVolumePath)
            {
                path = path.Insert(2, Path.DirectorySeparatorChar.ToString());
            }
            try
            {
                string parentDir = Path.GetDirectoryName(path);
                if (string.IsNullOrEmpty(parentDir))
                {
                    return null;
                }
                char separator = GetOriginalSeparator(path);
                if (!parentDir.EndsWith(separator.ToString()))
                {
                    if (parentDir.Length == 2 && parentDir[1] == ':')
                    {
                        parentDir += separator;
                    }
                    else
                    {
                        parentDir += separator;
                    }
                }
                return parentDir;
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException("无效的路径格式", nameof(path), ex);
            }
        }
        private static char GetOriginalSeparator(string path)
        {
            if (path.Contains('/'))
                return '/';
            if (path.Contains('\\'))
                return '\\';
            return Path.DirectorySeparatorChar;
        }
    }
}
