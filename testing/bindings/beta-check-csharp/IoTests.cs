using Xunit;
using GBLN;

namespace GBLN.Tests;

/// <summary>
/// I/O Tests for GBLN C# Binding (BETA v0.9.0 Certification #900)
///
/// This template covers 6 tests:
/// - File operations (2): Read/write GBLN files
/// - XZ compression (2): Read/write XZ-compressed GBLN files
/// - Error handling (2): File not found, invalid paths, corrupted files
///
/// C# uses System.IO for file operations.
/// XZ compression uses SharpCompress or similar library.
///
/// Based on actual C# binding I/O patterns from bindings/csharp/tests/GBLN.Tests/IoTests.cs
/// </summary>
public class IoTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _testFile;
    private readonly string _testFileXz;

    public IoTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"gbln_test_{Guid.NewGuid()}");
        Directory.CreateDirectory(_tempDir);
        _testFile = Path.Combine(_tempDir, "test.gbln");
        _testFileXz = Path.Combine(_tempDir, "test.gbln.xz");
    }

    public void Dispose()
    {
        // Clean up test files
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    // ========================================
    // File Operations Tests (2 tests)
    // ========================================

    [Fact]
    public void WriteFile_AndReadFile_PreservesData()
    {
        // Arrange
        var user = new Dictionary<string, object?>
        {
            ["id"] = 12345L,
            ["name"] = "Alice Johnson",
            ["age"] = 30L,
            ["active"] = true
        };

        // Act: Write to file
        Io.WriteFile(_testFile, user);
        Assert.True(File.Exists(_testFile));

        // Act: Read from file
        var readData = Io.ReadFile(_testFile);

        // Assert
        Assert.NotNull(readData);
        var dict = Assert.IsType<Dictionary<string, object?>>(readData);
        Assert.Equal(12345L, dict["id"]);
        Assert.Equal("Alice Johnson", dict["name"]);
        Assert.Equal(30L, dict["age"]);
        Assert.True((bool)dict["active"]!);
    }

    [Fact]
    public void WriteFile_WithConfig_FormatsCorrectly()
    {
        // Arrange
        var data = new Dictionary<string, object?>
        {
            ["value"] = 42L,
            ["text"] = "Hello World"
        };

        // Act: Write with pretty formatting
        var prettyConfig = GblnConfig.Pretty(indent: 2);
        Io.WriteFile(_testFile, data, prettyConfig);
        Assert.True(File.Exists(_testFile));

        // Assert: Verify file content is formatted
        var content = File.ReadAllText(_testFile);
        Assert.Contains("\n", content); // Has newlines (pretty format)

        // Act: Read back
        var readData = Io.ReadFile(_testFile);
        var dict = Assert.IsType<Dictionary<string, object?>>(readData);

        // Assert
        Assert.Equal(42L, dict["value"]);
        Assert.Equal("Hello World", dict["text"]);
    }

    // ========================================
    // XZ Compression Tests (2 tests)
    // ========================================

    [Fact]
    public void WriteFileXz_AndReadFileXz_PreservesData()
    {
        // Arrange: Create test data with 10 employees
        var employees = new Dictionary<string, object?>();

        for (int i = 1; i <= 10; i++)
        {
            var employee = new Dictionary<string, object?>
            {
                ["id"] = (long)i,
                ["name"] = $"Employee {i}",
                ["salary"] = 50000L + (i * 1000L)
            };
            employees[$"emp{i}"] = employee;
        }

        var root = new Dictionary<string, object?>
        {
            ["employees"] = employees
        };

        // Act: Write XZ-compressed file
        Io.WriteFileXz(_testFileXz, root);
        Assert.True(File.Exists(_testFileXz));

        // Assert: Verify file is compressed
        var compressedSize = new FileInfo(_testFileXz).Length;
        Assert.True(compressedSize > 0);

        // Act: Read XZ-compressed file
        var readData = Io.ReadFileXz(_testFileXz);

        // Assert
        Assert.NotNull(readData);
        var dict = Assert.IsType<Dictionary<string, object?>>(readData);
        var readEmployees = Assert.IsType<Dictionary<string, object?>>(dict["employees"]);
        Assert.Equal(10, readEmployees.Count);

        var emp1 = Assert.IsType<Dictionary<string, object?>>(readEmployees["emp1"]);
        Assert.Equal(1L, emp1["id"]);
        Assert.Equal("Employee 1", emp1["name"]);
    }

    [Fact]
    public void XzCompression_ReducesFileSize_Significantly()
    {
        // Arrange: Create large test data
        var largeData = new Dictionary<string, object?>();

        for (int i = 0; i < 100; i++)
        {
            var record = new Dictionary<string, object?>
            {
                ["id"] = (long)i,
                ["name"] = $"Name {i}",
                ["description"] = string.Concat(Enumerable.Repeat("This is a longer description text that repeats. ", 10))
            };
            largeData[$"record{i}"] = record;
        }

        var root = new Dictionary<string, object?>
        {
            ["data"] = largeData
        };

        // Act: Write both uncompressed and compressed
        var uncompressedPath = Path.Combine(_tempDir, "large.gbln");
        var compressedPath = Path.Combine(_tempDir, "large.gbln.xz");

        var uncompressedConfig = GblnConfig.Uncompressed();
        Io.WriteFile(uncompressedPath, root, uncompressedConfig);

        var compressedConfig = new GblnConfig { Compress = true };
        Io.WriteFileXz(compressedPath, root, compressedConfig);

        // Assert: Compressed should be significantly smaller
        var uncompressedSize = new FileInfo(uncompressedPath).Length;
        var compressedSize = new FileInfo(compressedPath).Length;

        Assert.True(compressedSize < uncompressedSize);
        Assert.True(compressedSize < uncompressedSize / 2); // At least 50% compression
    }

    // ========================================
    // Error Handling Tests (2 tests)
    // ========================================

    [Fact]
    public void ReadFile_NonExistentFile_ThrowsIoException()
    {
        // Arrange
        var nonExistent = Path.Combine(_tempDir, "does_not_exist.gbln");

        // Act & Assert
        Assert.Throws<IoException>(() => Io.ReadFile(nonExistent));

        var nonExistentXz = Path.Combine(_tempDir, "does_not_exist.gbln.xz");
        Assert.Throws<IoException>(() => Io.ReadFileXz(nonExistentXz));
    }

    [Fact]
    public void ReadFile_InvalidContent_ThrowsException()
    {
        // Arrange: Write invalid GBLN content
        File.WriteAllText(_testFile, "invalid{syntax");

        // Act & Assert
        Assert.ThrowsAny<GblnException>(() => Io.ReadFile(_testFile));

        // Arrange: Write corrupted XZ file
        File.WriteAllBytes(_testFileXz, new byte[] { 0x01, 0x02, 0x03, 0x04 });

        // Act & Assert
        Assert.ThrowsAny<GblnException>(() => Io.ReadFileXz(_testFileXz));
    }
}
