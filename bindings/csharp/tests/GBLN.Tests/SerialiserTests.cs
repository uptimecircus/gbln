using Xunit;
using GBLN;

namespace GBLN.Tests;

/// <summary>
/// Tests for GBLN Serialiser functionality
/// </summary>
public class SerialiserTests
{
    [Fact]
    public void ToString_SimpleInteger_ReturnsValidGbln()
    {
        // Arrange
        const long value = 25;

        // Act
        var result = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("25", result);
        Assert.Contains("<i8>", result);
    }

    [Fact]
    public void ToString_SimpleString_ReturnsValidGbln()
    {
        // Arrange
        const string value = "Alice";

        // Act
        var result = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("Alice", result);
        Assert.Contains("<s", result);
    }

    [Fact]
    public void ToString_SimpleBoolean_ReturnsValidGbln()
    {
        // Arrange
        const bool value = true;

        // Act
        var result = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("<b>", result);
        Assert.Contains("(t)", result);
    }

    [Fact]
    public void ToString_SimpleBooleanFalse_ReturnsValidGbln()
    {
        // Arrange
        const bool value = false;

        // Act
        var result = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("<b>", result);
        Assert.Contains("(f)", result);
    }

    [Fact]
    public void ToString_Null_ReturnsValidGbln()
    {
        // Arrange
        object? value = null;

        // Act
        var result = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("<n>", result);
        Assert.Contains("()", result);
    }

    [Fact]
    public void ToString_SimpleFloat_ReturnsValidGbln()
    {
        // Arrange
        const double value = 19.99;

        // Act
        var result = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("19.99", result);
        Assert.Contains("<f", result);
    }

    [Fact]
    public void ToString_SimpleDictionary_ReturnsValidGbln()
    {
        // Arrange
        var value = new Dictionary<string, object?>
        {
            ["id"] = 12345L,
            ["name"] = "Alice"
        };

        // Act
        var result = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("id<", result);
        Assert.Contains("12345", result);
        Assert.Contains("name<", result);
        Assert.Contains("Alice", result);
    }

    [Fact]
    public void ToString_NestedDictionary_ReturnsValidGbln()
    {
        // Arrange
        var value = new Dictionary<string, object?>
        {
            ["name"] = "Tech Corp",
            ["address"] = new Dictionary<string, object?>
            {
                ["city"] = "London",
                ["postcode"] = "SW1A 1AA"
            }
        };

        // Act
        var result = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("Tech Corp", result);
        Assert.Contains("London", result);
        Assert.Contains("SW1A 1AA", result);
    }

    [Fact]
    public void ToString_SimpleList_ReturnsValidGbln()
    {
        // Arrange
        var value = new List<object?> { "rust", "python", "golang" };

        // Act
        var result = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("rust", result);
        Assert.Contains("python", result);
        Assert.Contains("golang", result);
        Assert.Contains("[", result);
        Assert.Contains("]", result);
    }

    [Fact]
    public void ToString_ListOfDictionaries_ReturnsValidGbln()
    {
        // Arrange
        var value = new List<object?>
        {
            new Dictionary<string, object?> { ["id"] = 1L, ["name"] = "Alice" },
            new Dictionary<string, object?> { ["id"] = 2L, ["name"] = "Bob" }
        };

        // Act
        var result = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("Alice", result);
        Assert.Contains("Bob", result);
        Assert.Contains("[", result);
        Assert.Contains("]", result);
    }

    [Fact]
    public void ToString_AllIntegerTypes_ReturnsValidGbln()
    {
        // Arrange
        var value = new Dictionary<string, object?>
        {
            ["small"] = (sbyte)-128,
            ["medium"] = (short)-32768,
            ["large"] = -2147483648,
            ["huge"] = -9223372036854775808L,
            ["u_small"] = (byte)255,
            ["u_medium"] = (ushort)65535,
            ["u_large"] = 4294967295U
        };

        // Act
        var result = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("-128", result);
        Assert.Contains("255", result);
    }

    [Fact]
    public void ToString_MiniMode_ProducesCompactOutput()
    {
        // Arrange
        var value = new Dictionary<string, object?>
        {
            ["id"] = 12345L,
            ["name"] = "Alice"
        };

        // Act
        var result = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.NotNull(result);
        // Mini mode should have minimal whitespace
        Assert.DoesNotContain("\n", result);
    }

    [Fact]
    public void ToStringPretty_ProducesFormattedOutput()
    {
        // Arrange
        var value = new Dictionary<string, object?>
        {
            ["id"] = 12345L,
            ["name"] = "Alice"
        };

        // Act
        var result = Serialiser.ToStringPretty(value);

        // Assert
        Assert.NotNull(result);
        // Pretty mode should have newlines and indentation
        Assert.Contains("\n", result);
    }

    [Fact]
    public void ToString_ComplexNestedStructure_ReturnsValidGbln()
    {
        // Arrange
        var value = new Dictionary<string, object?>
        {
            ["company"] = "Tech Corp",
            ["employees"] = new List<object?>
            {
                new Dictionary<string, object?>
                {
                    ["id"] = 1L,
                    ["name"] = "Alice",
                    ["skills"] = new List<object?> { "rust", "python" }
                },
                new Dictionary<string, object?>
                {
                    ["id"] = 2L,
                    ["name"] = "Bob",
                    ["skills"] = new List<object?> { "golang", "javascript" }
                }
            },
            ["address"] = new Dictionary<string, object?>
            {
                ["city"] = "London",
                ["country"] = "UK"
            }
        };

        // Act
        var result = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("Tech Corp", result);
        Assert.Contains("Alice", result);
        Assert.Contains("Bob", result);
        Assert.Contains("rust", result);
        Assert.Contains("London", result);
    }

    [Fact]
    public void ToString_NullInput_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => Serialiser.ToString(null!, mini: true));
    }

    [Fact]
    public void TryToString_ValidInput_ReturnsTrue()
    {
        // Arrange
        const long value = 25;

        // Act
        var success = Serialiser.TryToString(value, out var result);

        // Assert
        Assert.True(success);
        Assert.NotNull(result);
        Assert.Contains("25", result);
    }

    [Fact]
    public void TryToString_NullInput_ReturnsFalse()
    {
        // Act
        var success = Serialiser.TryToString(null!, out var result);

        // Assert
        Assert.False(success);
        Assert.Null(result);
    }

    [Fact]
    public void RoundTrip_SimpleInteger_PreservesValue()
    {
        // Arrange
        const long original = 42;

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(42L, result);
    }

    [Fact]
    public void RoundTrip_SimpleString_PreservesValue()
    {
        // Arrange
        const string original = "Hello World";

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Hello World", result);
    }

    [Fact]
    public void RoundTrip_SimpleBoolean_PreservesValue()
    {
        // Arrange
        const bool original = true;

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        Assert.True((bool)result);
    }

    [Fact]
    public void RoundTrip_SimpleDictionary_PreservesStructure()
    {
        // Arrange
        var original = new Dictionary<string, object?>
        {
            ["id"] = 12345L,
            ["name"] = "Alice",
            ["active"] = true
        };

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal(12345L, dict["id"]);
        Assert.Equal("Alice", dict["name"]);
        Assert.True((bool)dict["active"]!);
    }

    [Fact]
    public void RoundTrip_NestedStructure_PreservesFullStructure()
    {
        // Arrange
        var original = new Dictionary<string, object?>
        {
            ["company"] = "Tech Corp",
            ["employees"] = new List<object?>
            {
                new Dictionary<string, object?> { ["id"] = 1L, ["name"] = "Alice" },
                new Dictionary<string, object?> { ["id"] = 2L, ["name"] = "Bob" }
            }
        };

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal("Tech Corp", dict["company"]);

        var employees = Assert.IsType<List<object?>>(dict["employees"]);
        Assert.Equal(2, employees.Count);

        var emp1 = Assert.IsType<Dictionary<string, object?>>(employees[0]);
        Assert.Equal(1L, emp1["id"]);
        Assert.Equal("Alice", emp1["name"]);
    }

    [Fact]
    public void RoundTrip_WithPrettyFormat_PreservesValue()
    {
        // Arrange
        var original = new Dictionary<string, object?>
        {
            ["id"] = 123L,
            ["name"] = "Test"
        };

        // Act
        var prettyGbln = Serialiser.ToStringPretty(original);
        var result = Parser.Parse(prettyGbln);

        // Assert
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal(123L, dict["id"]);
        Assert.Equal("Test", dict["name"]);
    }

    [Fact]
    public void ToString_IntegerTypeSelection_UsesSmallestType()
    {
        // Arrange - value fits in i8
        const long small = 100;

        // Act
        var result = Serialiser.ToString(small, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("<i8>", result);
    }

    [Fact]
    public void ToString_LargeInteger_UsesLargerType()
    {
        // Arrange - value requires i16
        const long medium = 1000;

        // Act
        var result = Serialiser.ToString(medium, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("<i16>", result);
    }

    [Fact]
    public void ToString_StringSizeSelection_UsesAppropriateSize()
    {
        // Arrange - short string
        const string short_str = "Hi";

        // Act
        var result = Serialiser.ToString(short_str, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("<s", result);
    }

    [Fact]
    public void ToString_EmptyList_ReturnsValidGbln()
    {
        // Arrange
        var empty = new List<object?>();

        // Act
        var result = Serialiser.ToString(empty, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("[", result);
        Assert.Contains("]", result);
    }

    [Fact]
    public void ToString_EmptyDictionary_ReturnsValidGbln()
    {
        // Arrange
        var empty = new Dictionary<string, object?>();

        // Act
        var result = Serialiser.ToString(empty, mini: true);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("{", result);
        Assert.Contains("}", result);
    }
}
