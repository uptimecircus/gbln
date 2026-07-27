using Xunit;
using GBLN;

namespace GBLN.Tests;

/// <summary>
/// Tests for GBLN round-trip conversion (C# → GBLN → C#)
/// </summary>
public class RoundtripTests
{
    [Fact]
    public void RoundTrip_Integer_PreservesValue()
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
    public void RoundTrip_NegativeInteger_PreservesValue()
    {
        // Arrange
        const long original = -128;

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(-128L, result);
    }

    [Fact]
    public void RoundTrip_LargeInteger_PreservesValue()
    {
        // Arrange
        const long original = 9223372036854775807; // i64 max

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(9223372036854775807L, result);
    }

    [Fact]
    public void RoundTrip_String_PreservesValue()
    {
        // Arrange
        const string original = "Hello, World!";

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Hello, World!", result);
    }

    [Fact]
    public void RoundTrip_EmptyString_PreservesValue()
    {
        // Arrange
        const string original = "";

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("", result);
    }

    [Fact]
    public void RoundTrip_UnicodeString_PreservesValue()
    {
        // Arrange
        const string original = "Hello 世界 🌍";

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Hello 世界 🌍", result);
    }

    [Fact]
    public void RoundTrip_BooleanTrue_PreservesValue()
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
    public void RoundTrip_BooleanFalse_PreservesValue()
    {
        // Arrange
        const bool original = false;

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        Assert.False((bool)result);
    }

    [Fact]
    public void RoundTrip_Float_PreservesValue()
    {
        // Arrange
        const double original = 3.14159;

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3.14159, (double)result, precision: 5);
    }

    [Fact]
    public void RoundTrip_SimpleDictionary_PreservesStructure()
    {
        // Arrange
        var original = new Dictionary<string, object?>
        {
            ["id"] = 123L,
            ["name"] = "Alice",
            ["active"] = true
        };

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal(3, dict.Count);
        Assert.Equal(123L, dict["id"]);
        Assert.Equal("Alice", dict["name"]);
        Assert.True((bool)dict["active"]!);
    }

    [Fact]
    public void RoundTrip_NestedDictionary_PreservesStructure()
    {
        // Arrange
        var original = new Dictionary<string, object?>
        {
            ["user"] = new Dictionary<string, object?>
            {
                ["id"] = 456L,
                ["name"] = "Bob"
            }
        };

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        var outer = Assert.IsType<Dictionary<string, object?>>(result);
        var inner = Assert.IsType<Dictionary<string, object?>>(outer["user"]);
        Assert.Equal(456L, inner["id"]);
        Assert.Equal("Bob", inner["name"]);
    }

    [Fact]
    public void RoundTrip_SimpleList_PreservesOrder()
    {
        // Arrange
        var original = new List<object?> { "alpha", "beta", "gamma" };

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        var list = Assert.IsType<List<object?>>(result);
        Assert.Equal(3, list.Count);
        Assert.Equal("alpha", list[0]);
        Assert.Equal("beta", list[1]);
        Assert.Equal("gamma", list[2]);
    }

    [Fact]
    public void RoundTrip_ListOfIntegers_PreservesValues()
    {
        // Arrange
        var original = new List<object?> { 1L, 2L, 3L, 4L, 5L };

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        var list = Assert.IsType<List<object?>>(result);
        Assert.Equal(5, list.Count);
        Assert.Equal(1L, list[0]);
        Assert.Equal(5L, list[4]);
    }

    [Fact]
    public void RoundTrip_ListOfDictionaries_PreservesStructure()
    {
        // Arrange
        var original = new List<object?>
        {
            new Dictionary<string, object?> { ["id"] = 1L, ["name"] = "Alice" },
            new Dictionary<string, object?> { ["id"] = 2L, ["name"] = "Bob" }
        };

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        var list = Assert.IsType<List<object?>>(result);
        Assert.Equal(2, list.Count);

        var first = Assert.IsType<Dictionary<string, object?>>(list[0]);
        Assert.Equal(1L, first["id"]);
        Assert.Equal("Alice", first["name"]);

        var second = Assert.IsType<Dictionary<string, object?>>(list[1]);
        Assert.Equal(2L, second["id"]);
        Assert.Equal("Bob", second["name"]);
    }

    [Fact]
    public void RoundTrip_ComplexNestedStructure_PreservesAll()
    {
        // Arrange
        var original = new Dictionary<string, object?>
        {
            ["company"] = "Tech Corp",
            ["founded"] = 2020L,
            ["active"] = true,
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
                ["street"] = "123 Main St",
                ["city"] = "London",
                ["country"] = "UK"
            }
        };

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        var company = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal("Tech Corp", company["company"]);
        Assert.Equal(2020L, company["founded"]);
        Assert.True((bool)company["active"]!);

        var employees = Assert.IsType<List<object?>>(company["employees"]);
        Assert.Equal(2, employees.Count);

        var emp1 = Assert.IsType<Dictionary<string, object?>>(employees[0]);
        Assert.Equal(1L, emp1["id"]);
        Assert.Equal("Alice", emp1["name"]);
        var skills1 = Assert.IsType<List<object?>>(emp1["skills"]);
        Assert.Equal(2, skills1.Count);
        Assert.Equal("rust", skills1[0]);

        var address = Assert.IsType<Dictionary<string, object?>>(company["address"]);
        Assert.Equal("London", address["city"]);
    }

    [Fact]
    public void RoundTrip_EmptyDictionary_Preserves()
    {
        // Arrange
        var original = new Dictionary<string, object?>();

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Empty(dict);
    }

    [Fact]
    public void RoundTrip_EmptyList_Preserves()
    {
        // Arrange
        var original = new List<object?>();

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        var list = Assert.IsType<List<object?>>(result);
        Assert.Empty(list);
    }

    [Fact]
    public void RoundTrip_MiniAndPretty_ProduceSameResult()
    {
        // Arrange
        var original = new Dictionary<string, object?>
        {
            ["id"] = 999L,
            ["name"] = "Test"
        };

        // Act
        var miniGbln = Serialiser.ToString(original, mini: true);
        var prettyGbln = Serialiser.ToStringPretty(original);

        var miniResult = Parser.Parse(miniGbln);
        var prettyResult = Parser.Parse(prettyGbln);

        // Assert
        var miniDict = Assert.IsType<Dictionary<string, object?>>(miniResult);
        var prettyDict = Assert.IsType<Dictionary<string, object?>>(prettyResult);

        Assert.Equal(miniDict["id"], prettyDict["id"]);
        Assert.Equal(miniDict["name"], prettyDict["name"]);
    }

    [Fact]
    public void RoundTrip_MultipleRounds_StaysStable()
    {
        // Arrange
        var original = new Dictionary<string, object?>
        {
            ["id"] = 42L,
            ["name"] = "Stability Test"
        };

        // Act - do 3 round trips
        var round1 = Serialiser.RoundTrip(original);
        var round2 = Serialiser.RoundTrip(round1);
        var round3 = Serialiser.RoundTrip(round2);

        // Assert
        var dict1 = Assert.IsType<Dictionary<string, object?>>(round1);
        var dict2 = Assert.IsType<Dictionary<string, object?>>(round2);
        var dict3 = Assert.IsType<Dictionary<string, object?>>(round3);

        Assert.Equal(dict1["id"], dict2["id"]);
        Assert.Equal(dict2["id"], dict3["id"]);
        Assert.Equal(dict1["name"], dict2["name"]);
        Assert.Equal(dict2["name"], dict3["name"]);
    }

    [Fact]
    public void RoundTrip_SpecialCharactersInString_Preserves()
    {
        // Arrange
        const string original = "Special: <>&\"'()[]{}";

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Special: <>&\"'()[]{}", result);
    }

    [Fact]
    public void RoundTrip_WhitespaceInString_Preserves()
    {
        // Arrange
        const string original = "Line 1\nLine 2\tTabbed";

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Line 1\nLine 2\tTabbed", result);
    }

    [Fact]
    public void RoundTrip_MixedTypes_PreservesAll()
    {
        // Arrange
        var original = new Dictionary<string, object?>
        {
            ["int"] = 42L,
            ["str"] = "test",
            ["bool"] = true,
            ["float"] = 3.14,
            ["list"] = new List<object?> { 1L, 2L, 3L },
            ["nested"] = new Dictionary<string, object?> { ["key"] = "value" }
        };

        // Act
        var result = Serialiser.RoundTrip(original);

        // Assert
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal(6, dict.Count);
        Assert.Equal(42L, dict["int"]);
        Assert.Equal("test", dict["str"]);
        Assert.True((bool)dict["bool"]!);
        Assert.Equal(3.14, (double)dict["float"]!, precision: 2);
        Assert.IsType<List<object?>>(dict["list"]);
        Assert.IsType<Dictionary<string, object?>>(dict["nested"]);
    }
}
