#nullable enable
using System;
using System.IO;
using System.Linq;

namespace NotepadPlusPlus.Utilities
{
    public static class FileHelper
    {
        public static bool IsTextFile(string filePath)
        {
            var textExtensions = new[] { ".txt", ".cs", ".xml", ".xaml", ".json", ".js", ".css", ".html", ".htm", ".md", ".log" };
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return textExtensions.Contains(extension);
        }

        public static string GetFileIcon(string filePath, bool isDirectory)
        {
            if (isDirectory)
                return "Icons/folder.png";

            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return extension switch
            {
                ".txt" => "Icons/text.png",
                ".cs" => "Icons/csharp.png",
                ".xml" or ".xaml" => "Icons/xml.png",
                ".json" => "Icons/json.png",
                _ => "Icons/file.png"
            };
        }

        public static long GetFileSize(string filePath)
        {
            try
            {
                return new FileInfo(filePath).Length;
            }
            catch
            {
                return 0;
            }
        }

        public static DateTime GetLastModified(string filePath)
        {
            try
            {
                return File.GetLastWriteTime(filePath);
            }
            catch
            {
                return DateTime.MinValue;
            }
        }

        public static string FormatFileSize(long sizeInBytes)
        {
            if (sizeInBytes < 1024)
                return $"{sizeInBytes} B";
            if (sizeInBytes < 1024 * 1024)
                return $"{sizeInBytes / 1024.0:F1} KB";
            if (sizeInBytes < 1024 * 1024 * 1024)
                return $"{sizeInBytes / (1024.0 * 1024.0):F1} MB";

            return $"{sizeInBytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
        }
    }
}