using System.Linq;
using NppUUIDPlugin;
using Xunit;

namespace NppUUIDPlugin.Tests
{
    public class UuidScannerTests
    {
        [Fact]
        public void Scan_SingleUuid_ReturnsOneEntry()
        {
            string text = "Here is a UUID: 550e8400-e29b-41d4-a716-446655440000 in text.";
            var results = UuidScanner.Scan(text);
            Assert.Single(results);
            Assert.Equal("550e8400-e29b-41d4-a716-446655440000", results[0].UuidString);
        }

        [Fact]
        public void Scan_MultipleUuids_ReturnsAll()
        {
            string text = "UUID1: 550e8400-e29b-41d4-a716-446655440000\nUUID2: 6ba7b810-9dad-11d1-80b4-00c04fd430c8";
            var results = UuidScanner.Scan(text);
            Assert.Equal(2, results.Count);
        }

        [Fact]
        public void Scan_DuplicateUuids_CollapsedToOne()
        {
            string text = "550e8400-e29b-41d4-a716-446655440000 and again 550e8400-e29b-41d4-a716-446655440000";
            var results = UuidScanner.Scan(text);
            Assert.Single(results);
        }

        [Fact]
        public void Scan_DuplicatesMixedCase_CollapsedToOne()
        {
            string text = "550e8400-e29b-41d4-a716-446655440000 and 550E8400-E29B-41D4-A716-446655440000";
            var results = UuidScanner.Scan(text);
            Assert.Single(results);
        }

        [Fact]
        public void Scan_NoUuids_ReturnsEmpty()
        {
            string text = "This is just normal text with no UUIDs.";
            var results = UuidScanner.Scan(text);
            Assert.Empty(results);
        }

        [Fact]
        public void Scan_EmptyString_ReturnsEmpty()
        {
            var results = UuidScanner.Scan("");
            Assert.Empty(results);
        }

        [Fact]
        public void Scan_NullString_ReturnsEmpty()
        {
            var results = UuidScanner.Scan(null);
            Assert.Empty(results);
        }

        [Fact]
        public void Scan_UuidWithoutHyphens_NotMatched()
        {
            string text = "550e8400e29b41d4a716446655440000";
            var results = UuidScanner.Scan(text);
            Assert.Empty(results);
        }

        [Fact]
        public void Scan_PartialUuid_NotMatched()
        {
            string text = "550e8400-e29b-41d4-a716";
            var results = UuidScanner.Scan(text);
            Assert.Empty(results);
        }

        [Fact]
        public void Scan_UuidEmbeddedInText_Matched()
        {
            string text = "prefix550e8400-e29b-41d4-a716-446655440000suffix";
            var results = UuidScanner.Scan(text);
            Assert.Single(results);
        }

        [Fact]
        public void UuidToBytes_KnownValue_CorrectBytes()
        {
            byte[] bytes = UuidScanner.UuidToBytes("550e8400-e29b-41d4-a716-446655440000");
            byte[] expected = { 85, 14, 132, 0, 226, 155, 65, 212, 167, 22, 68, 102, 85, 68, 0, 0 };
            Assert.Equal(expected, bytes);
        }

        [Fact]
        public void UuidToBytes_AllZeros_ReturnsZeros()
        {
            byte[] bytes = UuidScanner.UuidToBytes("00000000-0000-0000-0000-000000000000");
            Assert.All(bytes, b => Assert.Equal(0, b));
            Assert.Equal(16, bytes.Length);
        }

        [Fact]
        public void UuidToBytes_AllFFs_Returns255s()
        {
            byte[] bytes = UuidScanner.UuidToBytes("ffffffff-ffff-ffff-ffff-ffffffffffff");
            Assert.All(bytes, b => Assert.Equal(255, b));
            Assert.Equal(16, bytes.Length);
        }

        [Fact]
        public void BytesString_FormattedCorrectly()
        {
            var entry = new UuidEntry
            {
                UuidString = "550e8400-e29b-41d4-a716-446655440000",
                Bytes = UuidScanner.UuidToBytes("550e8400-e29b-41d4-a716-446655440000")
            };
            Assert.Equal("85, 14, 132, 0, 226, 155, 65, 212, 167, 22, 68, 102, 85, 68, 0, 0", entry.BytesString);
        }
    }
}
