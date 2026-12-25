// https://www.c-sharpcorner.com/article/csharp-convert-bytes-to-kb-mb-gb/

using System;

namespace cSharp2022.Helpers
{
    public static class FileSizeFormatter
    {
        private static readonly string[] Suffixes =
            { "Bytes", "KB", "MB", "GB", "TB", "PB" };

        public static string Format(long bytes)
        {
            int counter = 0;
            decimal number = bytes;

            while (Math.Round(number / 1024) >= 1)
            {
                number /= 1024;
                counter++;
            }

            return $"{number:n1}{Suffixes[counter]}";
        }
    }
}