using System;
using System.Drawing;
using System.IO;
using System.Linq;

namespace Auto_Test.輔助工具
{
    public static class 擴展類
    {
        public static string 截取str字符之前字符(this string s, string str)
        {
            int index = s.IndexOf(str);
            return s.Substring(0, index);
        }
        public static string 分離字符串(this string input, int index, char delimiter = ';')
        {
            if (string.IsNullOrEmpty(input) || index < 0)
                return string.Empty;
            int segmentCount = 0;
            int segmentStart = 0;
            int currentLength = 0;
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] == delimiter)
                {
                    if (segmentCount == index)
                    {
                        return input.Substring(segmentStart, currentLength);
                    }
                    segmentCount++;
                    segmentStart = i + 1;
                    currentLength = 0;
                }
                else
                {
                    currentLength++;
                }
            }
            if (segmentCount == index && currentLength > 0)
            {
                return input.Substring(segmentStart, currentLength);
            }
            return string.Empty;
        }
        public static string Left(this string s, int num)
        {
            return s.Substring(0, num);
        }
        public static string Right(this string s, int num)
        {
            return s.Substring(s.Length - num, num);
        }
        public static int toint(this string s)
        {
            int.TryParse(s, out int result);
            return result;
        }
        public static string RemoveRight(this string s, int num)
        {
            return s.Substring(0, s.Length - num - 1);
        }
        public static bool IsnullorEmpty(this string s)
        {
            return string.IsNullOrEmpty(s);
        }
        public static Bitmap DrawText(this Bitmap bmp, string text)
        {
            using (var shadowBrush = new SolidBrush(Color.Gold))
            {
                var shadowPos = new Point(30, 30);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.DrawString(text, new Font("Arial", 50), shadowBrush, shadowPos);
                }
            }
            return bmp;
        }
        public static void 删除此路径下最旧的bmp文件(this string folderPath, int maxFiles = 20)
        {
            try
            {
                DirectoryInfo directory = new DirectoryInfo(folderPath);
                FileInfo[] bmpFiles = directory.GetFiles("*.bmp");
                Console.WriteLine($"找到 {bmpFiles.Length} 个 BMP 文件");
                if (bmpFiles.Length > maxFiles)
                {
                    var filesToDelete = bmpFiles
                        .OrderBy(file => file.CreationTime)
                        .Take(bmpFiles.Length - maxFiles)
                        .ToList();
                    foreach (var file in filesToDelete)
                    {
                        try
                        {
                            file.Delete();
                        }
                        catch
                        {
                        }
                    }
                }
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"错误: 目录不存在 - {folderPath}");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"错误: 无权限访问目录 - {folderPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发生错误: {ex.Message}");
            }
        }
    }
}