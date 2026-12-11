using System;
using System.IO;

namespace MyWinFormsDemo
{
    internal static class IniSettingsReader
    {
        public static string ReadValue(
            string filePath,
            string sectionName,
            string keyName)
        {
            string? currentSection = null;

            foreach (string line in File.ReadLines(filePath))
            {
                string trimmedLine = line.Trim();

                if (trimmedLine.Length == 0 ||
                    trimmedLine.StartsWith(';') ||
                    trimmedLine.StartsWith('#'))
                {
                    continue;
                }

                if (trimmedLine.StartsWith("[") &&
                    trimmedLine.EndsWith("]"))
                {
                    currentSection = trimmedLine[1..^1].Trim();
                    continue;
                }

                if (!string.Equals(
                        currentSection,
                        sectionName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                int separatorIndex = trimmedLine.IndexOf('=');
                if (separatorIndex < 0)
                    continue;

                string key = trimmedLine[..separatorIndex].Trim();
                if (string.Equals(key, keyName, StringComparison.OrdinalIgnoreCase))
                    return trimmedLine[(separatorIndex + 1)..].Trim();
            }

            throw new InvalidDataException(
                $"INI 設定檔中找不到 [{sectionName}] 的 {keyName}。");
        }
    }
}
