using Xunit;
using GBLN;

namespace GBLN.Tests;

/// <summary>
/// Tests for value conversion between C# and GBLN types
/// </summary>
public class ValueConversionTests
{
    [Fact]
    public void Convert_SByteToGbln_UsesI8()
    {
        // Arrange
        sbyte value = -128;

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<i8>", gbln);
        Assert.Contains("-128", gbln);
    }

    [Fact]
    public void Convert_ByteToGbln_UsesU8()
    {
        // Arrange
        byte value = 255;

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<u8>", gbln);
        Assert.Contains("255", gbln);
    }

    [Fact]
    public void Convert_ShortToGbln_UsesI16()
    {
        // Arrange
        short value = -32768;

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<i16>", gbln);
        Assert.Contains("-32768", gbln);
    }

    [Fact]
    public void Convert_UShortToGbln_UsesU16()
    {
        // Arrange
        ushort value = 65535;

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<u16>", gbln);
        Assert.Contains("65535", gbln);
    }

    [Fact]
    public void Convert_IntToGbln_UsesI32()
    {
        // Arrange
        int value = -2147483648;

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<i32>", gbln);
    }

    [Fact]
    public void Convert_UIntToGbln_UsesU32()
    {
        // Arrange
        uint value = 4294967295;

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<u32>", gbln);
    }

    [Fact]
    public void Convert_LongToGbln_SelectsSmallestType()
    {
        // Arrange - value fits in i8
        long small = 100;

        // Act
        var gbln = Serialiser.ToString(small, mini: true);

        // Assert
        Assert.Contains("<i8>", gbln);
    }

    [Fact]
    public void Convert_LongToGbln_UsesI16WhenNeeded()
    {
        // Arrange - value requires i16
        long medium = 1000;

        // Act
        var gbln = Serialiser.ToString(medium, mini: true);

        // Assert
        Assert.Contains("<i16>", gbln);
    }

    [Fact]
    public void Convert_LongToGbln_UsesI32WhenNeeded()
    {
        // Arrange - value requires i32
        long large = 100000;

        // Act
        var gbln = Serialiser.ToString(large, mini: true);

        // Assert
        Assert.Contains("<i32>", gbln);
    }

    [Fact]
    public void Convert_LongToGbln_UsesI64ForVeryLarge()
    {
        // Arrange - value requires i64
        long huge = 9223372036854775807;

        // Act
        var gbln = Serialiser.ToString(huge, mini: true);

        // Assert
        Assert.Contains("<i64>", gbln);
    }

    [Fact]
    public void Convert_NegativeLongToGbln_SelectsSmallestSignedType()
    {
        // Arrange
        long negative = -100;

        // Act
        var gbln = Serialiser.ToString(negative, mini: true);

        // Assert
        Assert.Contains("<i8>", gbln);
    }

    [Fact]
    public void Convert_ULongToGbln_SelectsSmallestUnsignedType()
    {
        // Arrange - value fits in u8
        ulong small = 200;

        // Act
        var gbln = Serialiser.ToString(small, mini: true);

        // Assert
        Assert.Contains("<u8>", gbln);
    }

    [Fact]
    public void Convert_FloatToGbln_UsesF32()
    {
        // Arrange
        float value = 3.14f;

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<f32>", gbln);
        Assert.Contains("3.14", gbln);
    }

    [Fact]
    public void Convert_DoubleToGbln_UsesF64()
    {
        // Arrange
        double value = 2.71828;

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<f64>", gbln);
    }

    [Fact]
    public void Convert_ShortStringToGbln_UsesS64()
    {
        // Arrange - short string (default size)
        const string value = "Hello";

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<s64>", gbln);
        Assert.Contains("Hello", gbln);
    }

    [Fact]
    public void Convert_MediumStringToGbln_UsesS256()
    {
        // Arrange - string with 100 characters
        var value = new string('x', 100);

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<s256>", gbln);
    }

    [Fact]
    public void Convert_LongStringToGbln_UsesS1024()
    {
        // Arrange - string with 300 characters
        var value = new string('y', 300);

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<s1024>", gbln);
    }

    [Fact]
    public void Convert_EmptyStringToGbln_UsesS64()
    {
        // Arrange
        const string value = "";

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<s64>", gbln);
        Assert.Contains("()", gbln);
    }

    [Fact]
    public void Convert_BooleanTrueToGbln_UsesT()
    {
        // Arrange
        const bool value = true;

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<b>", gbln);
        Assert.Contains("(t)", gbln);
    }

    [Fact]
    public void Convert_BooleanFalseToGbln_UsesF()
    {
        // Arrange
        const bool value = false;

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<b>", gbln);
        Assert.Contains("(f)", gbln);
    }

    [Fact]
    public void Convert_NullToGbln_UsesN()
    {
        // Arrange
        object? value = null;

        // Act
        var gbln = Serialiser.ToString(value, mini: true);

        // Assert
        Assert.Contains("<n>", gbln);
        Assert.Contains("()", gbln);
    }

    [Fact]
    public void Convert_GblnI8ToCSharp_ReturnsLong()
    {
        // Arrange
        const string gbln = "value<i8>(42)";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<long>(result);
        Assert.Equal(42L, result);
    }

    [Fact]
    public void Convert_GblnU8ToCSharp_ReturnsLong()
    {
        // Arrange
        const string gbln = "value<u8>(200)";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<long>(result);
        Assert.Equal(200L, result);
    }

    [Fact]
    public void Convert_GblnU64MaxToCSharp_ReturnsULong()
    {
        // Arrange
        const string gbln = "value<u64>(18446744073709551615)";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<ulong>(result);
        Assert.Equal(18446744073709551615UL, result);
    }

    [Fact]
    public void Convert_GblnF32ToCSharp_ReturnsDouble()
    {
        // Arrange
        const string gbln = "value<f32>(3.14)";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<double>(result);
        Assert.Equal(3.14, (double)result, precision: 2);
    }

    [Fact]
    public void Convert_GblnF64ToCSharp_ReturnsDouble()
    {
        // Arrange
        const string gbln = "value<f64>(2.71828)";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<double>(result);
        Assert.Equal(2.71828, (double)result, precision: 5);
    }

    [Fact]
    public void Convert_GblnStringToCSharp_ReturnsString()
    {
        // Arrange
        const string gbln = "value<s64>(Hello World)";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<string>(result);
        Assert.Equal("Hello World", result);
    }

    [Fact]
    public void Convert_GblnBooleanTrueToCSharp_ReturnsTrue()
    {
        // Arrange
        const string gbln = "value<b>(t)";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<bool>(result);
        Assert.True((bool)result);
    }

    [Fact]
    public void Convert_GblnBooleanFalseToCSharp_ReturnsFalse()
    {
        // Arrange
        const string gbln = "value<b>(f)";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<bool>(result);
        Assert.False((bool)result);
    }

    [Fact]
    public void Convert_GblnNullToCSharp_ReturnsNull()
    {
        // Arrange
        const string gbln = "value<n>()";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Convert_GblnObjectToCSharp_ReturnsDictionary()
    {
        // Arrange
        const string gbln = "obj{id<u32>(123) name<s32>(Test)}";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.NotNull(result);
        Assert.IsType<Dictionary<string, object?>>(result);
    }

    [Fact]
    public void Convert_GblnArrayToCSharp_ReturnsList()
    {
        // Arrange
        const string gbln = "arr<s16>[one two three]";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<List<object?>>(result);
    }

    [Fact]
    public void Convert_CSharpDictionaryToGbln_CreatesObject()
    {
        // Arrange
        var dict = new Dictionary<string, object?>
        {
            ["key1"] = "value1",
            ["key2"] = 42L
        };

        // Act
        var gbln = Serialiser.ToString(dict, mini: true);

        // Assert
        // A dictionary is written as a document of named records (GBLN 1.0.1)
        Assert.Equal("key1<s64>(value1)key2<i8>(42)", gbln);
    }

    [Fact]
    public void Convert_CSharpListToGbln_CreatesArray()
    {
        // Arrange
        var list = new List<object?> { "a", "b", "c" };

        // Act
        var gbln = Serialiser.ToString(list, mini: true);

        // Assert
        Assert.Contains("[", gbln);
        Assert.Contains("]", gbln);
    }

    [Fact]
    public void Convert_CSharpArrayToGbln_CreatesArray()
    {
        // Arrange
        var array = new[] { 1L, 2L, 3L };

        // Act
        var gbln = Serialiser.ToString(array, mini: true);

        // Assert
        Assert.Contains("[", gbln);
        Assert.Contains("]", gbln);
        Assert.Contains("1", gbln);
        Assert.Contains("2", gbln);
        Assert.Contains("3", gbln);
    }

    [Fact]
    public void Convert_MixedTypesList_ConvertsAll()
    {
        // Arrange
        var mixed = new List<object?> { 42L, "text", true, 3.14 };

        // Act
        var gbln = Serialiser.ToString(mixed, mini: true);

        // Assert
        Assert.Contains("42", gbln);
        Assert.Contains("text", gbln);
        Assert.Contains("(t)", gbln);
        Assert.Contains("3.14", gbln);
    }

    [Fact]
    public void Convert_NestedStructure_PreservesHierarchy()
    {
        // Arrange
        var nested = new Dictionary<string, object?>
        {
            ["outer"] = new Dictionary<string, object?>
            {
                ["inner"] = new List<object?> { 1L, 2L, 3L }
            }
        };

        // Act
        var gbln = Serialiser.ToString(nested, mini: true);
        var result = Parser.Parse(gbln);

        // Assert
        var outerDict = Assert.IsType<Dictionary<string, object?>>(result);
        var innerDict = Assert.IsType<Dictionary<string, object?>>(outerDict["outer"]);
        var innerList = Assert.IsType<List<object?>>(innerDict["inner"]);
        Assert.Equal(3, innerList.Count);
    }

    [Fact]
    public void Convert_UnicodeCharacters_PreservesCorrectly()
    {
        // Arrange
        const string unicode = "Hello 世界 🌍";

        // Act
        var gbln = Serialiser.ToString(unicode, mini: true);
        var result = Parser.Parse(gbln);

        // Assert
        Assert.Equal("Hello 世界 🌍", result);
    }

    [Fact]
    public void Convert_SpecialCharactersInValue_HandlesCorrectly()
    {
        // Arrange
        const string special = "Test <tag> & (parens) [brackets]";

        // Act
        var gbln = Serialiser.ToString(special, mini: true);
        var result = Parser.Parse(gbln);

        // Assert
        Assert.Equal("Test <tag> & (parens) [brackets]", result);
    }
}
