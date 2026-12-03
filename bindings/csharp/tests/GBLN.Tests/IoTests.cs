using Xunit;
using GBLN;

namespace GBLN.Tests;

/// <summary>
/// Tests for GBLN I/O functionality
/// </summary>
public class IoTests
{
    private const string TempDir = "temp_test_files";

    public IoTests()
    {
        // Ensure temp directory exists
        if (!Directory.Exists(TempDir))
        {
            Directory.CreateDirectory(TempDir);
        }
    }

    [Fact]
    public void ReadFile_ValidFile_ReturnsCorrectData()
    {
        // Arrange
        const string path = "Fixtures/valid/simple.gbln";

        // Act
        var result = TestDocument.SingleRecord(Io.ReadFile(path));

        // Assert
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal(12345L, dict["id"]);
        Assert.Equal("Alice Johnson", dict["name"]);
        Assert.Equal(25L, dict["age"]);
        Assert.True((bool)dict["active"]!);
    }

    [Fact]
    public void ReadFile_NestedFile_ReturnsCorrectStructure()
    {
        // Arrange
        const string path = "Fixtures/valid/nested.gbln";

        // Act
        var result = TestDocument.SingleRecord(Io.ReadFile(path));

        // Assert
        Assert.NotNull(result);
        var company = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal("Tech Corp", company["name"]);

        var employees = Assert.IsType<List<object?>>(company["employees"]);
        Assert.Equal(2, employees.Count);

        var address = Assert.IsType<Dictionary<string, object?>>(company["address"]);
        Assert.Equal("London", address["city"]);
        Assert.Equal("SW1A 1AA", address["postcode"]);
    }

    [Fact]
    public void ReadFile_InvalidSyntax_ThrowsParseException()
    {
        // Arrange
        const string path = "Fixtures/invalid/bad-syntax.gbln";

        // Act & Assert
        Assert.Throws<ParseException>(() => Io.ReadFile(path));
    }

    [Fact]
    public void ReadFile_NonExistentFile_ThrowsIoException()
    {
        // Arrange
        const string path = "does-not-exist.gbln";

        // Act & Assert
        Assert.Throws<IoException>(() => Io.ReadFile(path));
    }

    [Fact]
    public void ReadFile_NullPath_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() => Io.ReadFile(null!));
    }

    [Fact]
    public void ReadFile_EmptyPath_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Io.ReadFile(""));
    }

    [Fact]
    public void WriteFile_SimpleDictionary_CreatesValidFile()
    {
        // Arrange
        var path = Path.Combine(TempDir, "test_write.gbln");
        var data = new Dictionary<string, object?>
        {
            ["id"] = 123L,
            ["name"] = "Test User"
        };

        try
        {
            // Act
            Io.WriteFile(path, data, mini: true);

            // Assert
            Assert.True(File.Exists(path));
            var content = File.ReadAllText(path);
            Assert.Contains("123", content);
            Assert.Contains("Test User", content);

            // Verify it can be read back
            var result = Io.ReadFile(path);
            Assert.NotNull(result);
            var dict = Assert.IsType<Dictionary<string, object?>>(result);
            Assert.Equal(123L, dict["id"]);
            Assert.Equal("Test User", dict["name"]);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    [Fact]
    public void WriteFile_NestedStructure_CreatesValidFile()
    {
        // Arrange
        var path = Path.Combine(TempDir, "test_nested.gbln");
        var data = new Dictionary<string, object?>
        {
            ["company"] = "Test Corp",
            ["address"] = new Dictionary<string, object?>
            {
                ["city"] = "London",
                ["postcode"] = "SW1A 1AA"
            }
        };

        try
        {
            // Act
            Io.WriteFile(path, data, mini: true);

            // Assert
            Assert.True(File.Exists(path));

            var result = Io.ReadFile(path);
            var company = Assert.IsType<Dictionary<string, object?>>(result);
            Assert.Equal("Test Corp", company["company"]);

            var address = Assert.IsType<Dictionary<string, object?>>(company["address"]);
            Assert.Equal("London", address["city"]);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    [Fact]
    public void WriteFilePretty_CreatesFormattedOutput()
    {
        // Arrange
        var path = Path.Combine(TempDir, "test_pretty.gbln");
        var data = new Dictionary<string, object?>
        {
            ["id"] = 123L,
            ["name"] = "Test"
        };

        try
        {
            // Act
            Io.WriteFilePretty(path, data);

            // Assert
            Assert.True(File.Exists(path));
            var content = File.ReadAllText(path);
            Assert.Contains("\n", content); // Should have newlines
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    [Fact]
    public void WriteFile_NullPath_ThrowsArgumentException()
    {
        // Arrange
        var data = new Dictionary<string, object?> { ["id"] = 1L };

        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() => Io.WriteFile(null!, data));
    }

    [Fact]
    public void WriteFile_EmptyPath_ThrowsArgumentException()
    {
        // Arrange
        var data = new Dictionary<string, object?> { ["id"] = 1L };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Io.WriteFile("", data));
    }

    [Fact]
    public void WriteFile_NullValue_ThrowsArgumentNullException()
    {
        // Arrange
        var path = Path.Combine(TempDir, "test.gbln");

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => Io.WriteFile(path, null!));
    }

    [Fact]
    public void TryReadFile_ValidFile_ReturnsTrue()
    {
        // Arrange
        const string path = "Fixtures/valid/simple.gbln";

        // Act
        var success = Io.TryReadFile(path, out var result);
        result = success ? TestDocument.SingleRecord(result) : null;

        // Assert
        Assert.True(success);
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Contains("id", dict.Keys);
    }

    [Fact]
    public void TryReadFile_InvalidFile_ReturnsFalse()
    {
        // Arrange
        const string path = "does-not-exist.gbln";

        // Act
        var success = Io.TryReadFile(path, out var result);

        // Assert
        Assert.False(success);
        Assert.Null(result);
    }

    [Fact]
    public void TryWriteFile_ValidData_ReturnsTrue()
    {
        // Arrange
        var path = Path.Combine(TempDir, "test_try_write.gbln");
        var data = new Dictionary<string, object?> { ["id"] = 999L };

        try
        {
            // Act
            var success = Io.TryWriteFile(path, data);

            // Assert
            Assert.True(success);
            Assert.True(File.Exists(path));
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    [Fact]
    public async Task ReadFileAsync_ValidFile_ReturnsCorrectData()
    {
        // Arrange
        const string path = "Fixtures/valid/simple.gbln";

        // Act
        var result = TestDocument.SingleRecord(await Io.ReadFileAsync(path));

        // Assert
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal(12345L, dict["id"]);
    }

    [Fact]
    public async Task WriteFileAsync_ValidData_CreatesFile()
    {
        // Arrange
        var path = Path.Combine(TempDir, "test_async.gbln");
        var data = new Dictionary<string, object?>
        {
            ["id"] = 456L,
            ["name"] = "Async Test"
        };

        try
        {
            // Act
            await Io.WriteFileAsync(path, data, mini: true);

            // Assert
            Assert.True(File.Exists(path));
            var result = await Io.ReadFileAsync(path);
            var dict = Assert.IsType<Dictionary<string, object?>>(result);
            Assert.Equal(456L, dict["id"]);
            Assert.Equal("Async Test", dict["name"]);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    [Fact]
    public async Task WriteFilePrettyAsync_CreatesFormattedFile()
    {
        // Arrange
        var path = Path.Combine(TempDir, "test_pretty_async.gbln");
        var data = new Dictionary<string, object?>
        {
            ["id"] = 789L,
            ["name"] = "Pretty Async"
        };

        try
        {
            // Act
            await Io.WriteFilePrettyAsync(path, data);

            // Assert
            Assert.True(File.Exists(path));
            var content = await File.ReadAllTextAsync(path);
            Assert.Contains("\n", content);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    [Fact]
    public void RoundTrip_WriteAndReadFile_PreservesData()
    {
        // Arrange
        var path = Path.Combine(TempDir, "test_roundtrip.gbln");
        var original = new Dictionary<string, object?>
        {
            ["id"] = 42L,
            ["name"] = "Roundtrip Test",
            ["active"] = true,
            ["tags"] = new List<object?> { "test", "io" }
        };

        try
        {
            // Act
            Io.WriteFile(path, original, mini: true);
            var result = Io.ReadFile(path);

            // Assert
            Assert.NotNull(result);
            var dict = Assert.IsType<Dictionary<string, object?>>(result);
            Assert.Equal(42L, dict["id"]);
            Assert.Equal("Roundtrip Test", dict["name"]);
            Assert.True((bool)dict["active"]!);

            var tags = Assert.IsType<List<object?>>(dict["tags"]);
            Assert.Equal(2, tags.Count);
            Assert.Equal("test", tags[0]);
            Assert.Equal("io", tags[1]);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    [Fact]
    public void RoundTrip_PrettyFormat_PreservesData()
    {
        // Arrange
        var path = Path.Combine(TempDir, "test_pretty_roundtrip.gbln");
        var original = new Dictionary<string, object?>
        {
            ["company"] = "Test Corp",
            ["employees"] = new List<object?>
            {
                new Dictionary<string, object?> { ["id"] = 1L, ["name"] = "Alice" }
            }
        };

        try
        {
            // Act
            Io.WriteFilePretty(path, original);
            var result = Io.ReadFile(path);

            // Assert
            var dict = Assert.IsType<Dictionary<string, object?>>(result);
            Assert.Equal("Test Corp", dict["company"]);

            var employees = Assert.IsType<List<object?>>(dict["employees"]);
            Assert.Single(employees);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    [Fact]
    public void WriteFile_OverwritesExistingFile()
    {
        // Arrange
        var path = Path.Combine(TempDir, "test_overwrite.gbln");
        var first = new Dictionary<string, object?> { ["id"] = 1L };
        var second = new Dictionary<string, object?> { ["id"] = 2L };

        try
        {
            // Act
            Io.WriteFile(path, first, mini: true);
            Io.WriteFile(path, second, mini: true);

            // Assert
            var result = Io.ReadFile(path);
            var dict = Assert.IsType<Dictionary<string, object?>>(result);
            Assert.Equal(2L, dict["id"]); // Should have second value
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
