using Xunit;
using GBLN;

namespace GBLN.Tests;

/// <summary>
/// Parse Tests for GBLN C# Binding (BETA v0.9.0 Certification #900)
///
/// This template covers 24 parse tests:
/// - Primitive types (15): i8, i16, i32, i64, u8, u16, u32, u64, f32, f64, bool (t/f/true/false), null, string
/// - Error handling (4): invalid syntax, type mismatch, out of range, malformed input
/// - UTF-8 support (3): Unicode characters, emojis, multi-byte sequences
/// - Type validation (1): Type hint enforcement
/// - General Function Test (1): MANDATORY round-trip test
///
/// Based on actual C# binding test patterns from bindings/csharp/tests/GBLN.Tests/ParserTests.cs
/// C# uses xUnit, Dictionary&lt;string, object?&gt;, List&lt;object?&gt;, and long for integers.
/// </summary>
public class ParseTests
{
    // ========================================
    // Primitive Type Tests (15 tests)
    // ========================================

    [Fact]
    public void Parse_I8_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "value<i8>(42)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.NotNull(result);
        Assert.IsType<long>(result);
        Assert.Equal(42L, result);

        // Test negative value
        const string gblnNeg = "value<i8>(-42)";
        var resultNeg = Parser.Parse(gblnNeg);
        Assert.Equal(-42L, resultNeg);

        // Test boundary values
        const string gblnMin = "value<i8>(-128)";
        var resultMin = Parser.Parse(gblnMin);
        Assert.Equal(-128L, resultMin);

        const string gblnMax = "value<i8>(127)";
        var resultMax = Parser.Parse(gblnMax);
        Assert.Equal(127L, resultMax);
    }

    [Fact]
    public void Parse_I16_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "value<i16>(1000)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.Equal(1000L, result);

        // Test boundary values
        const string gblnMin = "value<i16>(-32768)";
        var resultMin = Parser.Parse(gblnMin);
        Assert.Equal(-32768L, resultMin);

        const string gblnMax = "value<i16>(32767)";
        var resultMax = Parser.Parse(gblnMax);
        Assert.Equal(32767L, resultMax);
    }

    [Fact]
    public void Parse_I32_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "value<i32>(100000)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.Equal(100000L, result);

        // Test boundary values
        const string gblnMin = "value<i32>(-2147483648)";
        var resultMin = Parser.Parse(gblnMin);
        Assert.Equal(-2147483648L, resultMin);

        const string gblnMax = "value<i32>(2147483647)";
        var resultMax = Parser.Parse(gblnMax);
        Assert.Equal(2147483647L, resultMax);
    }

    [Fact]
    public void Parse_I64_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "value<i64>(9223372036854775807)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.Equal(9223372036854775807L, result);

        // Test negative large value
        const string gblnNeg = "value<i64>(-9223372036854775808)";
        var resultNeg = Parser.Parse(gblnNeg);
        Assert.Equal(-9223372036854775808L, resultNeg);
    }

    [Fact]
    public void Parse_U8_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "value<u8>(255)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.Equal(255L, result);

        // Test zero
        const string gblnZero = "value<u8>(0)";
        var resultZero = Parser.Parse(gblnZero);
        Assert.Equal(0L, resultZero);
    }

    [Fact]
    public void Parse_U16_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "value<u16>(65535)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.Equal(65535L, result);
    }

    [Fact]
    public void Parse_U32_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "value<u32>(4294967295)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.Equal(4294967295L, result);
    }

    [Fact]
    public void Parse_U64_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "value<u64>(18446744073709551615)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.IsType<ulong>(result);
        Assert.Equal(18446744073709551615UL, result);
    }

    [Fact]
    public void Parse_F32_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "value<f32>(3.14159)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.NotNull(result);
        Assert.IsType<double>(result);
        Assert.Equal(3.14159, (double)result, precision: 5);

        // Test negative float
        const string gblnNeg = "value<f32>(-2.71828)";
        var resultNeg = Parser.Parse(gblnNeg);
        Assert.Equal(-2.71828, (double)resultNeg, precision: 5);
    }

    [Fact]
    public void Parse_F64_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "value<f64>(2.718281828459045)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.Equal(2.718281828459045, (double)result, precision: 15);
    }

    [Fact]
    public void Parse_BooleanTrue_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln1 = "value<b>(t)";
        const string gbln2 = "value<b>(true)";

        // Act
        var result1 = Parser.Parse(gbln1);
        var result2 = Parser.Parse(gbln2);

        // Assert
        Assert.True((bool)result1);
        Assert.True((bool)result2);
    }

    [Fact]
    public void Parse_BooleanFalse_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln1 = "value<b>(f)";
        const string gbln2 = "value<b>(false)";

        // Act
        var result1 = Parser.Parse(gbln1);
        var result2 = Parser.Parse(gbln2);

        // Assert
        Assert.False((bool)result1);
        Assert.False((bool)result2);
    }

    [Fact]
    public void Parse_Null_ReturnsNull()
    {
        // Arrange
        const string gbln = "value<n>(null)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.Null(result);

        // Test empty null
        const string gblnEmpty = "value<n>()";
        var resultEmpty = Parser.Parse(gblnEmpty);
        Assert.Null(resultEmpty);
    }

    [Fact]
    public void Parse_StringTypes_ReturnsCorrectValue()
    {
        // s16 string
        const string gbln16 = "name<s16>(Alice)";
        var result16 = Parser.Parse(gbln16);
        Assert.Equal("Alice", result16);

        // s64 string
        const string gbln64 = "description<s64>(This is a longer description)";
        var result64 = Parser.Parse(gbln64);
        Assert.Equal("This is a longer description", result64);

        // Empty string
        const string gblnEmpty = "empty<s8>()";
        var resultEmpty = Parser.Parse(gblnEmpty);
        Assert.Equal("", resultEmpty);
    }

    [Fact]
    public void Parse_StringWithSpaces_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "message<s64>(Hello World from GBLN)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.Equal("Hello World from GBLN", result);
    }

    // ========================================
    // Error Handling Tests (4 tests)
    // ========================================

    [Fact]
    public void Parse_InvalidSyntax_ThrowsParseException()
    {
        Assert.Throws<ParseException>(() => Parser.Parse("invalid{syntax"));
        Assert.Throws<ParseException>(() => Parser.Parse("missing<i32>"));
    }

    [Fact]
    public void Parse_TypeMismatch_ThrowsParseException()
    {
        Assert.Throws<ParseException>(() => Parser.Parse("value<i32>(not_a_number)"));
        Assert.Throws<ParseException>(() => Parser.Parse("value<b>(123)"));
    }

    [Fact]
    public void Parse_OutOfRange_ThrowsParseException()
    {
        Assert.Throws<ParseException>(() => Parser.Parse("value<i8>(999)")); // 999 > 127
        Assert.Throws<ParseException>(() => Parser.Parse("value<u8>(-1)")); // negative for unsigned
    }

    [Fact]
    public void Parse_MalformedInput_ThrowsParseException()
    {
        Assert.Throws<ParseException>(() => Parser.Parse("value<i32>(42"));
        Assert.Throws<ParseException>(() => Parser.Parse("value<i32>42)"));
    }

    // ========================================
    // UTF-8 Support Tests (3 tests)
    // ========================================

    [Fact]
    public void Parse_UnicodeCharacters_ReturnsCorrectValue()
    {
        // Chinese characters
        const string gbln = "city<s16>(北京)";
        var result = Parser.Parse(gbln);
        Assert.Equal("北京", result);

        // German umlauts
        const string gblnDe = "city<s16>(München)";
        var resultDe = Parser.Parse(gblnDe);
        Assert.Equal("München", resultDe);
    }

    [Fact]
    public void Parse_Emoji_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "greeting<s32>(Hello 👋 World 🌍)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.Equal("Hello 👋 World 🌍", result);
    }

    [Fact]
    public void Parse_MultibyteSequences_ReturnsCorrectValue()
    {
        // Arrange
        const string gbln = "mixed<s64>(ASCII + UTF-8: café, naïve, 日本語)";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        Assert.Equal("ASCII + UTF-8: café, naïve, 日本語", result);
    }

    // ========================================
    // Type Validation Test (1 test)
    // ========================================

    [Fact]
    public void Parse_TypeValidation_EnforcesTypeHints()
    {
        // Type hint must match actual value type
        Assert.Throws<ParseException>(() => Parser.Parse("value<i8>(3.14)")); // float in integer type
        Assert.Throws<ParseException>(() => Parser.Parse("value<f32>(text)")); // string in float type
    }

    // ========================================
    // MANDATORY: General Function Test (1 test)
    // ========================================

    [Fact]
    public void Parse_GeneralFunctionTest_RoundTripSuccess()
    {
        // Arrange
        const string inputGbln = @"user{
            id<u32>(12345)
            name<s64>(Alice Johnson)
            age<i8>(30)
            active<b>(true)
            scores<u8>[95 87 92]
        }";

        // Step 1: Parse GBLN input
        var data = Parser.Parse(inputGbln);
        Assert.NotNull(data);

        // Step 2: Access parsed data
        var dict = Assert.IsType<Dictionary<string, object?>>(data);
        Assert.Equal(12345L, dict["id"]);
        Assert.Equal("Alice Johnson", dict["name"]);
        Assert.Equal(30L, dict["age"]);
        Assert.True((bool)dict["active"]!);

        var scores = Assert.IsType<List<object?>>(dict["scores"]);
        Assert.Equal(3, scores.Count);
        Assert.Equal(95L, scores[0]);
        Assert.Equal(87L, scores[1]);
        Assert.Equal(92L, scores[2]);

        // Step 3: Serialize back to GBLN
        var outputGbln = Serialiser.Serialise(data);
        Assert.NotNull(outputGbln);
        Assert.NotEmpty(outputGbln);

        // Step 4: Parse again
        var reparsedData = Parser.Parse(outputGbln);
        Assert.NotNull(reparsedData);

        // Step 5: Verify data integrity (round-trip)
        var reparsedDict = Assert.IsType<Dictionary<string, object?>>(reparsedData);
        Assert.Equal(12345L, reparsedDict["id"]);
        Assert.Equal("Alice Johnson", reparsedDict["name"]);
        Assert.Equal(30L, reparsedDict["age"]);
        Assert.True((bool)reparsedDict["active"]!);

        var reparsedScores = Assert.IsType<List<object?>>(reparsedDict["scores"]);
        Assert.Equal(3, reparsedScores.Count);
        Assert.Equal(95L, reparsedScores[0]);
        Assert.Equal(87L, reparsedScores[1]);
        Assert.Equal(92L, reparsedScores[2]);
    }
}
