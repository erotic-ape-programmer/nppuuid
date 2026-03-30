using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace NppUUIDPlugin
{
    public class SettingsManager
    {
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(
            string section, string key, string defaultValue,
            StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(
            string section, string key, string value, string filePath);

        private readonly string _iniPath;

        public bool MonitoringEnabled { get; set; } = true;
        public bool PanelVisible { get; set; } = true;
        public string SortMode { get; set; } = "InsertOrder";
        public int MaxHistory { get; set; } = 50;
        public List<string> History { get; set; } = new List<string>();

        public SettingsManager(string iniPath)
        {
            _iniPath = iniPath;
        }

        public void Load()
        {
            if (!File.Exists(_iniPath))
                return;

            MonitoringEnabled = ReadBool("Settings", "MonitoringEnabled", true);
            PanelVisible = ReadBool("Settings", "PanelVisible", true);
            SortMode = ReadString("Settings", "SortMode", "InsertOrder");
            MaxHistory = ReadInt("Settings", "MaxHistory", 50);

            History.Clear();
            int count = ReadInt("History", "Count", 0);
            for (int i = 1; i <= count && i <= MaxHistory; i++)
            {
                string uuid = ReadString("History", "UUID" + i, "");
                if (!string.IsNullOrEmpty(uuid))
                    History.Add(uuid);
            }
        }

        public void Save()
        {
            string dir = Path.GetDirectoryName(_iniPath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            WriteString("Settings", "MonitoringEnabled", MonitoringEnabled ? "1" : "0");
            WriteString("Settings", "PanelVisible", PanelVisible ? "1" : "0");
            WriteString("Settings", "SortMode", SortMode);
            WriteString("Settings", "MaxHistory", MaxHistory.ToString());

            int count = Math.Min(History.Count, MaxHistory);
            WriteString("History", "Count", count.ToString());
            for (int i = 0; i < count; i++)
            {
                WriteString("History", "UUID" + (i + 1), History[i]);
            }
        }

        public void AddToHistory(string uuid)
        {
            History.Remove(uuid);
            History.Insert(0, uuid);
            while (History.Count > MaxHistory)
                History.RemoveAt(History.Count - 1);
        }

        private string ReadString(string section, string key, string defaultValue)
        {
            var sb = new StringBuilder(512);
            GetPrivateProfileString(section, key, defaultValue, sb, sb.Capacity, _iniPath);
            return sb.ToString();
        }

        private bool ReadBool(string section, string key, bool defaultValue)
        {
            return ReadString(section, key, defaultValue ? "1" : "0") == "1";
        }

        private int ReadInt(string section, string key, int defaultValue)
        {
            string val = ReadString(section, key, defaultValue.ToString());
            return int.TryParse(val, out int result) ? result : defaultValue;
        }

        private void WriteString(string section, string key, string value)
        {
            WritePrivateProfileString(section, key, value, _iniPath);
        }
    }
}
