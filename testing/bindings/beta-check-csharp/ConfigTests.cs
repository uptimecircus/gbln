using Xunit;
using GBLN;

namespace GBLN.Tests;

/// <summary>
/// GblnConfig Tests for GBLN C# Binding (BETA v0.9.0 Certification #900)
///
/// This template covers 7 tests:
/// - Config creation (2): init-only properties, default values
/// - Config options (3): MiniMode, compression, comments
/// - Config validation (2): invalid options, boundary conditions
///
/// Based on actual C# binding patterns from bindings/csharp/src/GBLN/GblnConfig.cs
/// C# uses init-only properties (C# 9+) for immutable configuration.
/// </summary>
public class ConfigTests
{
    // ========================================
    // Config Creation Tests (2 tests)
    // ========================================

    [Fact]
    public void Create_ConfigWithInitProperties_ReturnsCorrectValues()
    {
        // Arrange & Act
        var config = new GblnConfig
        {
            MiniMode = false,
            Compress = true,
            CompressionLevel = 6,
            Indent = 2,
            StripComments = true
        };

        // Assert
        Assert.NotNull(config);
        Assert.False(config.MiniMode);
        Assert.True(config.Compress);
        Assert.Equal(6, config.CompressionLevel);
        Assert.Equal(2, config.Indent);
        Assert.True(config.StripComments);
    }

    [Fact]
    public void Create_ConfigWithDefaults_ReturnsDefaultValues()
    {
        // Arrange & Act
        var config = new GblnConfig();

        // Assert
        Assert.NotNull(config);
        Assert.True(config.MiniMode); // Default: MINI mode enabled
        Assert.True(config.Compress); // Default: compression enabled
        Assert.Equal(6, config.CompressionLevel); // Default: level 6
        Assert.Equal(2, config.Indent); // Default: 2 spaces
        Assert.True(config.StripComments); // Default: strip comments

        // Test static Default property
        var defaultConfig = GblnConfig.Default;
        Assert.NotNull(defaultConfig);
        Assert.True(defaultConfig.MiniMode);
    }

    // ========================================
    // Config Options Tests (3 tests)
    // ========================================

    [Fact]
    public void ConfigOption_MiniMode_SerializesCorrectly()
    {
        // Arrange
        var user = new Dictionary<string, object?>
        {
            ["id"] = 12345L,
            ["name"] = "Alice"
        };

        // Act: MINI mode (compact, no whitespace)
        var miniConfig = GblnConfig.Mini();
        var miniOutput = Serialiser.Serialise(user, miniConfig);

        // Assert
        Assert.NotNull(miniOutput);
        Assert.DoesNotContain("\n", miniOutput); // No newlines
        Assert.Contains("id", miniOutput);

        // Act: Pretty mode (formatted with whitespace)
        var prettyConfig = GblnConfig.Pretty(indent: 2);
        var prettyOutput = Serialiser.Serialise(user, prettyConfig);

        // Assert
        Assert.NotNull(prettyOutput);
        Assert.Contains("\n", prettyOutput); // Has newlines
    }

    [Fact]
    public void ConfigOption_Compression_WorksCorrectly()
    {
        // Arrange
        var data = new Dictionary<string, object?>
        {
            ["value"] = 42L,
            ["text"] = "Hello World"
        };

        var tempPath = Path.GetTempFileName();

        try
        {
            // Act: With compression
            var compressedConfig = new GblnConfig { Compress = true };
            Io.WriteFile(tempPath + ".xz", data, compressedConfig);
            Assert.True(File.Exists(tempPath + ".xz"));

            var readCompressed = Io.ReadFile(tempPath + ".xz", compressedConfig);
            var dictCompressed = Assert.IsType<Dictionary<string, object?>>(readCompressed);
            Assert.Equal(42L, dictCompressed["value"]);

            // Act: Without compression
            var uncompressedConfig = GblnConfig.Uncompressed();
            Io.WriteFile(tempPath, data, uncompressedConfig);
            Assert.True(File.Exists(tempPath));

            var readUncompressed = Io.ReadFile(tempPath, uncompressedConfig);
            var dictUncompressed = Assert.IsType<Dictionary<string, object?>>(readUncompressed);
            Assert.Equal(42L, dictUncompressed["value"]);
        }
        finally
        {
            // Cleanup
            if (File.Exists(tempPath)) File.Delete(tempPath);
            if (File.Exists(tempPath + ".xz")) File.Delete(tempPath + ".xz");
        }
    }

    [Fact]
    public void ConfigOption_StripComments_WorksCorrectly()
    {
        // Arrange
        var data = new Dictionary<string, object?>
        {
            ["id"] = 12345L,
            ["name"] = "Alice"
        };

        // Act: With comments stripped
        var stripConfig = new GblnConfig { StripComments = true };
        var strippedOutput = Serialiser.Serialise(data, stripConfig);

        // Assert
        Assert.NotNull(strippedOutput);
        Assert.DoesNotContain(":|", strippedOutput); // No comment markers

        // Act: With comments preserved (if supported)
        var keepConfig = new GblnConfig { StripComments = false };
        var keptOutput = Serialiser.Serialise(data, keepConfig);

        // Assert
        Assert.NotNull(keptOutput);
        // Note: Comments may not be added during serialization
    }

    // ========================================
    // Config Validation Tests (2 tests)
    // ========================================

    [Fact]
    public void Validate_InvalidCompressionLevel_ThrowsValidationException()
    {
        // Arrange
        var invalidConfig1 = new GblnConfig { CompressionLevel = -1 };
        var invalidConfig2 = new GblnConfig { CompressionLevel = 10 };

        // Act & Assert
        Assert.Throws<ValidationException>(() => invalidConfig1.Validate());
        Assert.Throws<ValidationException>(() => invalidConfig2.Validate());
    }

    [Fact]
    public void Validate_BoundaryConditions_WorksCorrectly()
    {
        // Minimum valid indent
        var minIndent = new GblnConfig { Indent = 0 };
        minIndent.Validate(); // Should not throw
        Assert.Equal(0, minIndent.Indent);

        // Maximum reasonable indent
        var maxIndent = new GblnConfig { Indent = 8 };
        maxIndent.Validate(); // Should not throw
        Assert.Equal(8, maxIndent.Indent);

        // Invalid negative indent
        var negIndent = new GblnConfig { Indent = -1 };
        Assert.Throws<ValidationException>(() => negIndent.Validate());

        // Invalid too large indent
        var hugeIndent = new GblnConfig { Indent = 100 };
        Assert.Throws<ValidationException>(() => hugeIndent.Validate());

        // All valid options combined
        var allOptions = new GblnConfig
        {
            MiniMode = true,
            Compress = true,
            CompressionLevel = 6,
            Indent = 4,
            StripComments = false
        };
        allOptions.Validate(); // Should not throw
    }
}
