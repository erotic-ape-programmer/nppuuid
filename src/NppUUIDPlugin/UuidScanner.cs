using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace NppUUIDPlugin
{
    public class UuidEntry
    {
        public string UuidString { get; set; }
        public byte[] Bytes { get; set; }
        public DateTime DetectedAt { get; set; }

        public string BytesString
        {
            get { return string.Join(", ", Bytes.Select(b => b.ToString())); }
        }
    }

    public static class UuidScanner
    {
        private static readonly Regex UuidPattern = new Regex(
            @"[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}",
            RegexOptions.Compiled);

        public static List<UuidEntry> Scan(string text)
        {
            if (string.IsNullOrEmpty(text))
                return new List<UuidEntry>();

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var results = new List<UuidEntry>();

            foreach (Match match in UuidPattern.Matches(text))
            {
                string uuid = match.Value.ToLowerInvariant();
                if (seen.Add(uuid))
                {
                    results.Add(new UuidEntry
                    {
                        UuidString = uuid,
                        Bytes = UuidToBytes(uuid),
                        DetectedAt = DateTime.Now
                    });
                }
            }

            return results;
        }

        public static byte[] UuidToBytes(string uuid)
        {
            string hex = uuid.Replace("-", "");
            var bytes = new byte[16];
            for (int i = 0; i < 16; i++)
            {
                bytes[i] = byte.Parse(hex.Substring(i * 2, 2), NumberStyles.HexNumber);
            }
            return bytes;
        }
    }
}
