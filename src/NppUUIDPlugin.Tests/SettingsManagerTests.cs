using System;
using System.IO;
using NppUUIDPlugin;
using Xunit;

namespace NppUUIDPlugin.Tests
{
    public class SettingsManagerTests : IDisposable
    {
        private readonly string _tempIniPath;

        public SettingsManagerTests()
        {
            _tempIniPath = Path.Combine(Path.GetTempPath(), $"NppUUIDPluginTest_{Guid.NewGuid()}.ini");
        }

        public void Dispose()
        {
            if (File.Exists(_tempIniPath))
                File.Delete(_tempIniPath);
        }

        [Fact]
        public void SaveAndLoad_Preferences_RoundTrip()
        {
            var writer = new SettingsManager(_tempIniPath);
            writer.MonitoringEnabled = false;
            writer.PanelVisible = false;
            writer.SortMode = "Descending";
            writer.MaxHistory = 25;
            writer.Save();

            var reader = new SettingsManager(_tempIniPath);
            reader.Load();

            Assert.False(reader.MonitoringEnabled);
            Assert.False(reader.PanelVisible);
            Assert.Equal("Descending", reader.SortMode);
            Assert.Equal(25, reader.MaxHistory);
        }

        [Fact]
        public void SaveAndLoad_History_RoundTrip()
        {
            var writer = new SettingsManager(_tempIniPath);
            writer.History.Add("550e8400-e29b-41d4-a716-446655440000");
            writer.History.Add("6ba7b810-9dad-11d1-80b4-00c04fd430c8");
            writer.Save();

            var reader = new SettingsManager(_tempIniPath);
            reader.Load();

            Assert.Equal(2, reader.History.Count);
            Assert.Equal("550e8400-e29b-41d4-a716-446655440000", reader.History[0]);
            Assert.Equal("6ba7b810-9dad-11d1-80b4-00c04fd430c8", reader.History[1]);
        }

        [Fact]
        public void Load_MissingFile_UsesDefaults()
        {
            var settings = new SettingsManager(@"C:\nonexistent\path\test.ini");
            settings.Load();

            Assert.True(settings.MonitoringEnabled);
            Assert.True(settings.PanelVisible);
            Assert.Equal("InsertOrder", settings.SortMode);
            Assert.Equal(50, settings.MaxHistory);
            Assert.Empty(settings.History);
        }

        [Fact]
        public void AddToHistory_RespectsMaxLimit()
        {
            var settings = new SettingsManager(_tempIniPath);
            settings.MaxHistory = 3;

            settings.AddToHistory("uuid-1");
            settings.AddToHistory("uuid-2");
            settings.AddToHistory("uuid-3");
            settings.AddToHistory("uuid-4");

            Assert.Equal(3, settings.History.Count);
            Assert.Equal("uuid-4", settings.History[0]);
            Assert.DoesNotContain("uuid-1", settings.History);
        }

        [Fact]
        public void AddToHistory_DuplicateMovesToTop()
        {
            var settings = new SettingsManager(_tempIniPath);
            settings.AddToHistory("uuid-1");
            settings.AddToHistory("uuid-2");
            settings.AddToHistory("uuid-1");

            Assert.Equal(2, settings.History.Count);
            Assert.Equal("uuid-1", settings.History[0]);
            Assert.Equal("uuid-2", settings.History[1]);
        }
    }
}
