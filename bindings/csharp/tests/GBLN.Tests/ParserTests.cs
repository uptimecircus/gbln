using Xunit;
using GBLN;

namespace GBLN.Tests;

/// <summary>
/// Tests for GBLN Parser functionality
/// </summary>
public class ParserTests
{
    [Fact]
    public void Parse_SimpleInteger_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "age<i8>(25)";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<long>(result);
        Assert.Equal(25L, result);
    }

    [Fact]
    public void Parse_SimpleString_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "name<s32>(Alice)";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<string>(result);
        Assert.Equal("Alice", result);
    }

    [Fact]
    public void Parse_SimpleBoolean_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "active<b>(t)";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<bool>(result);
        Assert.True((bool)result);
    }

    [Fact]
    public void Parse_SimpleBooleanFalse_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "inactive<b>(f)";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<bool>(result);
        Assert.False((bool)result);
    }

    [Fact]
    public void Parse_SimpleNull_ReturnsNull()
    {
        // Arrange
        const string gbln = "empty<n>()";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Parse_SimpleFloat_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "price<f32>(19.99)";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.IsType<double>(result);
        Assert.Equal(19.99, (double)result, precision: 2);
    }

    [Fact]
    public void Parse_SimpleObject_ReturnsCorrectDictionary()
    {
        // Arrange
        const string gbln = @"user{
            id<u32>(12345)
            name<s64>(Alice)
        }";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal(2, dict.Count);
        Assert.Equal(12345L, dict["id"]);
        Assert.Equal("Alice", dict["name"]);
    }

    [Fact]
    public void Parse_NestedObject_ReturnsCorrectStructure()
    {
        // Arrange
        const string gbln = @"company{
            name<s64>(Tech Corp)
            address{
                city<s32>(London)
                postcode<s16>(SW1A 1AA)
            }
        }";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        var company = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal("Tech Corp", company["name"]);

        var address = Assert.IsType<Dictionary<string, object?>>(company["address"]);
        Assert.Equal("London", address["city"]);
        Assert.Equal("SW1A 1AA", address["postcode"]);
    }

    [Fact]
    public void Parse_SimpleArray_ReturnsCorrectList()
    {
        // Arrange
        const string gbln = "tags<s16>[rust python golang]";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        var list = Assert.IsType<List<object?>>(result);
        Assert.Equal(3, list.Count);
        Assert.Equal("rust", list[0]);
        Assert.Equal("python", list[1]);
        Assert.Equal("golang", list[2]);
    }

    [Fact]
    public void Parse_ArrayOfObjects_ReturnsCorrectStructure()
    {
        // Arrange
        const string gbln = @"users[
            {id<u32>(1) name<s32>(Alice)}
            {id<u32>(2) name<s32>(Bob)}
        ]";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        var list = Assert.IsType<List<object?>>(result);
        Assert.Equal(2, list.Count);

        var user1 = Assert.IsType<Dictionary<string, object?>>(list[0]);
        Assert.Equal(1L, user1["id"]);
        Assert.Equal("Alice", user1["name"]);

        var user2 = Assert.IsType<Dictionary<string, object?>>(list[1]);
        Assert.Equal(2L, user2["id"]);
        Assert.Equal("Bob", user2["name"]);
    }

    [Fact]
    public void Parse_AllIntegerTypes_ReturnsCorrectValues()
    {
        // Arrange
        const string gbln = @"numbers{
            i8_val<i8>(-128)
            i16_val<i16>(-32768)
            i32_val<i32>(-2147483648)
            i64_val<i64>(-9223372036854775808)
            u8_val<u8>(255)
            u16_val<u16>(65535)
            u32_val<u32>(4294967295)
            u64_val<u64>(18446744073709551615)
        }";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal(-128L, dict["i8_val"]);
        Assert.Equal(-32768L, dict["i16_val"]);
        Assert.Equal(-2147483648L, dict["i32_val"]);
        Assert.Equal(-9223372036854775808L, dict["i64_val"]);
        Assert.Equal(255L, dict["u8_val"]);
        Assert.Equal(65535L, dict["u16_val"]);
        Assert.Equal(4294967295L, dict["u32_val"]);
        Assert.Equal(18446744073709551615UL, dict["u64_val"]);
    }

    [Fact]
    public void Parse_WithComments_IgnoresComments()
    {
        // Arrange
        const string gbln = @":| This is a comment
        user{
            :| User ID
            id<u32>(12345)
            :| User name
            name<s64>(Alice)
        }";

        // Act
        var result = TestDocument.SingleRecord(Parser.Parse(gbln));

        // Assert
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal(2, dict.Count);
        Assert.Equal(12345L, dict["id"]);
        Assert.Equal("Alice", dict["name"]);
    }

    [Fact]
    public void Parse_InvalidSyntax_ThrowsParseException()
    {
        // Arrange
        const string gbln = "user{ id<u32>(123)"; // Missing closing brace

        // Act & Assert
        Assert.Throws<ParseException>(() => Parser.Parse(gbln));
    }

    [Fact]
    public void Parse_InvalidType_ThrowsParseException()
    {
        // Arrange
        const string gbln = "age<i8>(abc)"; // Non-integer value

        // Act & Assert
        Assert.Throws<ParseException>(() => Parser.Parse(gbln));
    }

    [Fact]
    public void Parse_OutOfRange_ThrowsParseException()
    {
        // Arrange
        const string gbln = "age<i8>(999)"; // Out of range for i8

        // Act & Assert
        Assert.Throws<ParseException>(() => Parser.Parse(gbln));
    }

    [Fact]
    public void Parse_StringTooLong_ThrowsValidationException()
    {
        // Arrange
        const string gbln = "name<s4>(ThisIsWayTooLong)"; // 17 chars > 4

        // Act & Assert
        var ex = Assert.ThrowsAny<GblnException>(() => Parser.Parse(gbln));
        Assert.True(ex is ParseException or ValidationException);
    }

    [Fact]
    public void Parse_NullInput_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => Parser.Parse(null!));
    }

    [Fact]
    public void Parse_EmptyString_IsTheEmptyDocument()
    {
        // GBLN 1.0.1: a document of zero records
        var records = Assert.IsType<Dictionary<string, object?>>(Parser.Parse(""));
        Assert.Empty(records);
    }

    [Fact]
    public void TryParse_ValidInput_ReturnsTrue()
    {
        // Arrange
        const string gbln = "age<i8>(25)";

        // Act
        var success = Parser.TryParse(gbln, out var result);
        result = success ? TestDocument.SingleRecord(result) : null;

        // Assert
        Assert.True(success);
        Assert.NotNull(result);
        Assert.Equal(25L, result);
    }

    [Fact]
    public void TryParse_InvalidInput_ReturnsFalse()
    {
        // Arrange
        const string gbln = "invalid{";

        // Act
        var success = Parser.TryParse(gbln, out var result);

        // Assert
        Assert.False(success);
        Assert.Null(result);
    }

    [Fact]
    public async Task ParseAsync_ValidInput_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "name<s32>(Alice)";

        // Act
        var result = TestDocument.SingleRecord(await Parser.ParseAsync(gbln));

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Alice", result);
    }

    [Fact]
    public async Task ParseFileAsync_ValidInput_ReturnsCorrectValue()
    {
        // Arrange
        const string path = "Fixtures/valid/simple.gbln";

        // Act
        var result = TestDocument.SingleRecord(await Parser.ParseFileAsync(path));

        // Assert
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal(12345L, dict["id"]);
        Assert.Equal("Alice Johnson", dict["name"]);
        Assert.Equal(25L, dict["age"]);
        Assert.True((bool)dict["active"]!);
    }

    [Fact]
    public void ParseFile_ValidFile_ReturnsCorrectValue()
    {
        // Arrange
        const string path = "Fixtures/valid/simple.gbln";

        // Act
        var result = TestDocument.SingleRecord(Parser.ParseFile(path));

        // Assert
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Contains("id", dict.Keys);
        Assert.Contains("name", dict.Keys);
    }

    [Fact]
    public void ParseFile_NestedFile_ReturnsCorrectStructure()
    {
        // Arrange
        const string path = "Fixtures/valid/nested.gbln";

        // Act
        var result = TestDocument.SingleRecord(Parser.ParseFile(path));

        // Assert
        Assert.NotNull(result);
        var company = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal("Tech Corp", company["name"]);

        var employees = Assert.IsType<List<object?>>(company["employees"]);
        Assert.Equal(2, employees.Count);

        var address = Assert.IsType<Dictionary<string, object?>>(company["address"]);
        Assert.Equal("London", address["city"]);
    }

    [Fact]
    public void ParseFile_InvalidFile_ThrowsParseException()
    {
        // Arrange
        const string path = "Fixtures/invalid/bad-syntax.gbln";

        // Act & Assert
        Assert.Throws<ParseException>(() => Parser.ParseFile(path));
    }

    [Fact]
    public void ParseFile_NonExistentFile_ThrowsIoException()
    {
        // Arrange
        const string path = "does-not-exist.gbln";

        // Act & Assert
        Assert.Throws<IoException>(() => Parser.ParseFile(path));
    }

    [Fact]
    public void ParseFile_NullPath_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() => Parser.ParseFile(null!));
    }

    [Fact]
    public void ParseFile_EmptyPath_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Parser.ParseFile(""));
    }
}
