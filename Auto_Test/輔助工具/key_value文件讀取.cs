using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace Auto_Test.輔助工具
{
    public class ConfigReader
    {
        public static string GetConfigValue(
            string filePath,
            string key,
            bool trimQuotes = false)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("配置文件不存在", filePath);
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("键名不能为空");
            Encoding encoding = DetectFileEncoding(filePath);
            var lines = File.ReadAllLines(filePath, encoding);
            foreach (var line in lines)
            {
                if (IsTargetLine(line, key))
                {
                    return ExtractValueFromLine(line, key, trimQuotes);
                }
            }
            return null;
        }
        public static void SetConfigValue(
            string filePath,
            string key,
            string value,
            bool preserveFormatting = true,
            bool addIfMissing = true)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("配置文件不存在", filePath);
            Encoding encoding = DetectFileEncoding(filePath);
            var lines = File.ReadAllLines(filePath, encoding).ToList();
            bool keyExists = false;
            for (int i = 0; i < lines.Count; i++)
            {
                if (!IsTargetLine(lines[i], key)) continue;
                keyExists = true;
                lines[i] = UpdateConfigLine(lines[i], key, value, preserveFormatting);
                break;
            }
            if (!keyExists && addIfMissing)
            {
                lines.Add(FormatConfigLine(key, value));
            }
            File.WriteAllLines(filePath, lines, encoding);
        }
        private static Encoding DetectFileEncoding(string filePath)
        {
            byte[] bom = new byte[4];
            using (var file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                file.Read(bom, 0, 4);
            }
            if (bom[0] == 0xef && bom[1] == 0xbb && bom[2] == 0xbf) return Encoding.UTF8;
            if (bom[0] == 0xff && bom[1] == 0xfe) return Encoding.Unicode;
            if (bom[0] == 0xfe && bom[1] == 0xff) return Encoding.BigEndianUnicode;
            if (bom[0] == 0 && bom[1] == 0 && bom[2] == 0xfe && bom[3] == 0xff) return Encoding.UTF32;
            try
            {
                string content = File.ReadAllText(filePath, Encoding.Default);
                if (ContainsChineseCharacters(content))
                {
                    return Encoding.GetEncoding("GB2312");
                }
                return Encoding.UTF8;
            }
            catch
            {
                return Encoding.Default;
            }
        }
        private static bool ContainsChineseCharacters(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            return Regex.IsMatch(text, @"[\u4e00-\u9fff]");
        }
        private static bool IsTargetLine(string line, string key)
        {
            if (string.IsNullOrWhiteSpace(line))
                return false;
            string trimmedLine = line.Trim();
            if (trimmedLine.StartsWith("#") || trimmedLine.StartsWith("//") || trimmedLine.StartsWith(";"))
                return false;
            int keyPosition = line.IndexOf(key, StringComparison.OrdinalIgnoreCase);
            if (keyPosition < 0)
                return false;
            int equalsPosition = line.IndexOf('=', keyPosition);
            if (equalsPosition < keyPosition + key.Length)
                return false;
            char charBeforeKey = (keyPosition > 0) ? line[keyPosition - 1] : ' ';
            if (!char.IsWhiteSpace(charBeforeKey) && charBeforeKey != '=' && charBeforeKey != ':')
                return false;
            return true;
        }
        private static string ExtractValueFromLine(string line, string key, bool trimQuotes)
        {
            int keyIndex = line.IndexOf(key, StringComparison.OrdinalIgnoreCase);
            int equalsIndex = line.IndexOf('=', keyIndex + key.Length);
            if (equalsIndex < 0)
                return null;
            int valueStart = equalsIndex + 1;
            while (valueStart < line.Length && char.IsWhiteSpace(line[valueStart]))
                valueStart++;
            if (valueStart >= line.Length)
                return null;
            char quoteChar = line[valueStart];
            bool hasSingleQuote = quoteChar == '\'';
            bool hasDoubleQuote = quoteChar == '"';
            bool hasQuotes = hasSingleQuote || hasDoubleQuote;
            int valueEnd;
            if (hasQuotes)
            {
                valueEnd = line.IndexOf(quoteChar, valueStart + 1);
                if (valueEnd < 0)
                {
                    valueEnd = FindLineEnd(line, valueStart);
                }
                else
                {
                    valueEnd++;
                }
            }
            else
            {
                valueEnd = FindLineEnd(line, valueStart);
            }
            string value = (valueEnd <= line.Length)
                ? line.Substring(valueStart, valueEnd - valueStart).TrimEnd()
                : line.Substring(valueStart);
            return trimQuotes ? RemoveQuotes(value) : value;
        }
        private static string RemoveQuotes(string value)
        {
            if (string.IsNullOrEmpty(value)) return value;
            if (value.StartsWith("'") && value.EndsWith("'"))
            {
                return value.Substring(1, value.Length - 2);
            }
            if (value.StartsWith("\"") && value.EndsWith("\""))
            {
                return value.Substring(1, value.Length - 2);
            }
            return value;
        }
        private static string UpdateConfigLine(
            string original,
            string key,
            string value,
            bool preserveFormatting)
        {
            int keyIndex = original.IndexOf(key, StringComparison.OrdinalIgnoreCase);
            int equalsIndex = original.IndexOf('=', keyIndex + key.Length);
            if (equalsIndex < 0)
                return $"{key} = {value}";
            string prefix = original.Substring(0, keyIndex + key.Length);
            string separator = "";
            string comment = "";
            if (preserveFormatting)
            {
                int valueStart = equalsIndex + 1;
                while (valueStart < original.Length && char.IsWhiteSpace(original[valueStart]))
                {
                    separator += original[valueStart];
                    valueStart++;
                }
            }
            int commentIndex = original.IndexOf('#', equalsIndex + 1);
            if (commentIndex > 0)
            {
                comment = " " + original.Substring(commentIndex);
            }
            return $"{prefix}={separator}{value}{comment}";
        }
        private static string FormatConfigLine(string key, string value)
        {
            return $"{key} = {value}";
        }
        private static int FindLineEnd(string line, int start)
        {
            int commentPos = line.IndexOf("//", start);
            if (commentPos < 0) commentPos = line.IndexOf('#', start);
            if (commentPos < 0) commentPos = line.Length;
            int end = commentPos - 1;
            while (end >= start && char.IsWhiteSpace(line[end]))
                end--;
            return end + 1;
        }
    }
}
