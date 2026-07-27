using Xunit;
using GBLN;

namespace GBLN.Tests;

/// <summary>
/// Object and Array Tests for GBLN C# Binding (BETA v0.9.0 Certification #900)
///
/// This template covers 13 tests:
/// - Object parsing (4): nested objects, empty objects, complex structures
/// - Array parsing (4): typed arrays, mixed arrays, empty arrays, nested arrays
/// - Object creation (2): programmatic object construction
/// - Array creation (2): programmatic array construction
/// - Round-trip tests (1): object/array serialization and reparsing
///
/// Based on actual C# binding test patterns from bindings/csharp/tests/GBLN.Tests/ParserTests.cs
/// </summary>
public class ObjectArrayTests
{
    // ========================================
    // Object Parsing Tests (4 tests)
    // ========================================

    [Fact]
    public void Parse_NestedObject_ReturnsCorrectStructure()
    {
        // Arrange
        const string gbln = @"user{
            id<u32>(12345)
            profile{
                name<s64>(Alice Johnson)
                age<i8>(30)
                location{
                    city<s32>(San Francisco)
                    country<s16>(USA)
                }
            }
        }";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal(12345L, dict["id"]);

        var profile = Assert.IsType<Dictionary<string, object?>>(dict["profile"]);
        Assert.Equal("Alice Johnson", profile["name"]);
        Assert.Equal(30L, profile["age"]);

        var location = Assert.IsType<Dictionary<string, object?>>(profile["location"]);
        Assert.Equal("San Francisco", location["city"]);
        Assert.Equal("USA", location["country"]);
    }

    [Fact]
    public void Parse_EmptyObject_ReturnsEmptyDictionary()
    {
        // Arrange
        const string gbln = "empty{}";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Empty(dict);
    }

    [Fact]
    public void Parse_ComplexObject_ReturnsCorrectStructure()
    {
        // Arrange
        const string gbln = @"company{
            name<s64>(Tech Corp)
            employees<u16>(150)
            active<b>(true)
            departments{
                engineering<u8>(80)
                sales<u8>(40)
                hr<u8>(30)
            }
            ceo{
                name<s32>(John Doe)
                age<i8>(45)
            }
        }";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal("Tech Corp", dict["name"]);
        Assert.Equal(150L, dict["employees"]);
        Assert.True((bool)dict["active"]!);

        var departments = Assert.IsType<Dictionary<string, object?>>(dict["departments"]);
        Assert.Equal(80L, departments["engineering"]);
        Assert.Equal(40L, departments["sales"]);
        Assert.Equal(30L, departments["hr"]);

        var ceo = Assert.IsType<Dictionary<string, object?>>(dict["ceo"]);
        Assert.Equal("John Doe", ceo["name"]);
        Assert.Equal(45L, ceo["age"]);
    }

    [Fact]
    public void Parse_ObjectWithAllPrimitiveTypes_ReturnsCorrectValues()
    {
        // Arrange
        const string gbln = @"data{
            int8<i8>(-42)
            uint32<u32>(4294967295)
            float<f32>(3.14)
            text<s32>(Hello World)
            flag<b>(true)
            nothing<n>(null)
        }";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal(-42L, dict["int8"]);
        Assert.Equal(4294967295L, dict["uint32"]);
        Assert.Equal(3.14, (double)dict["float"]!, precision: 2);
        Assert.Equal("Hello World", dict["text"]);
        Assert.True((bool)dict["flag"]!);
        Assert.Null(dict["nothing"]);
    }

    // ========================================
    // Array Parsing Tests (4 tests)
    // ========================================

    [Fact]
    public void Parse_TypedArray_ReturnsCorrectList()
    {
        // Arrange
        const string gbln = "numbers<u8>[1 2 3 4 5]";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        var list = Assert.IsType<List<object?>>(result);
        Assert.Equal(5, list.Count);
        Assert.Equal(1L, list[0]);
        Assert.Equal(2L, list[1]);
        Assert.Equal(3L, list[2]);
        Assert.Equal(4L, list[3]);
        Assert.Equal(5L, list[4]);
    }

    [Fact]
    public void Parse_MixedArray_ReturnsCorrectList()
    {
        // Arrange
        const string gbln = "mixed[<i32>(42) <s16>(hello) <b>(true) <n>(null)]";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        var list = Assert.IsType<List<object?>>(result);
        Assert.Equal(4, list.Count);
        Assert.Equal(42L, list[0]);
        Assert.Equal("hello", list[1]);
        Assert.True((bool)list[2]!);
        Assert.Null(list[3]);
    }

    [Fact]
    public void Parse_EmptyArray_ReturnsEmptyList()
    {
        // Arrange
        const string gbln = "empty<i32>[]";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        var list = Assert.IsType<List<object?>>(result);
        Assert.Empty(list);
    }

    [Fact]
    public void Parse_NestedArrays_ReturnsCorrectStructure()
    {
        // Arrange
        const string gbln = @"matrix{
            row1<i32>[1 2 3]
            row2<i32>[4 5 6]
            row3<i32>[7 8 9]
        }";

        // Act
        var result = Parser.Parse(gbln);

        // Assert
        var dict = Assert.IsType<Dictionary<string, object?>>(result);

        var row1 = Assert.IsType<List<object?>>(dict["row1"]);
        Assert.Equal(3, row1.Count);
        Assert.Equal(1L, row1[0]);
        Assert.Equal(2L, row1[1]);
        Assert.Equal(3L, row1[2]);

        var row2 = Assert.IsType<List<object?>>(dict["row2"]);
        Assert.Equal(3, row2.Count);
        Assert.Equal(4L, row2[0]);
        Assert.Equal(5L, row2[1]);
        Assert.Equal(6L, row2[2]);
    }

    // ========================================
    // Object Creation Tests (2 tests)
    // ========================================

    [Fact]
    public void Create_ObjectProgrammatically_SerializesAndParses()
    {
        // Arrange
        var user = new Dictionary<string, object?>
        {
            ["id"] = 12345L,
            ["name"] = "Alice Johnson",
            ["age"] = 30L,
            ["active"] = true
        };

        // Act: Serialize to GBLN
        var gbln = Serialiser.Serialise(user);
        Assert.NotNull(gbln);
        Assert.NotEmpty(gbln);

        // Parse back
        var reparsed = Parser.Parse(gbln);
        var reparsedDict = Assert.IsType<Dictionary<string, object?>>(reparsed);

        // Assert
        Assert.Equal(12345L, reparsedDict["id"]);
        Assert.Equal("Alice Johnson", reparsedDict["name"]);
        Assert.Equal(30L, reparsedDict["age"]);
        Assert.True((bool)reparsedDict["active"]!);
    }

    [Fact]
    public void Create_NestedObjectProgrammatically_SerializesAndParses()
    {
        // Arrange
        var location = new Dictionary<string, object?>
        {
            ["city"] = "San Francisco",
            ["country"] = "USA"
        };

        var profile = new Dictionary<string, object?>
        {
            ["name"] = "Alice",
            ["location"] = location
        };

        // Act: Serialize to GBLN
        var gbln = Serialiser.Serialise(profile);
        Assert.NotNull(gbln);

        // Parse back
        var reparsed = Parser.Parse(gbln);
        var reparsedProfile = Assert.IsType<Dictionary<string, object?>>(reparsed);
        var reparsedLocation = Assert.IsType<Dictionary<string, object?>>(reparsedProfile["location"]);

        // Assert
        Assert.Equal("San Francisco", reparsedLocation["city"]);
        Assert.Equal("USA", reparsedLocation["country"]);
    }

    // ========================================
    // Array Creation Tests (2 tests)
    // ========================================

    [Fact]
    public void Create_ArrayProgrammatically_SerializesAndParses()
    {
        // Arrange
        var numbers = new List<object?> { 1L, 2L, 3L, 4L, 5L };

        // Act: Serialize to GBLN
        var gbln = Serialiser.Serialise(numbers);
        Assert.NotNull(gbln);

        // Parse back
        var reparsed = Parser.Parse(gbln);
        var reparsedList = Assert.IsType<List<object?>>(reparsed);

        // Assert
        Assert.Equal(5, reparsedList.Count);
        Assert.Equal(1L, reparsedList[0]);
        Assert.Equal(5L, reparsedList[4]);
    }

    [Fact]
    public void Create_MixedArrayProgrammatically_SerializesAndParses()
    {
        // Arrange
        var mixed = new List<object?> { 42L, "hello", true, null };

        // Act: Serialize to GBLN
        var gbln = Serialiser.Serialise(mixed);
        Assert.NotNull(gbln);

        // Parse back
        var reparsed = Parser.Parse(gbln);
        var reparsedList = Assert.IsType<List<object?>>(reparsed);

        // Assert
        Assert.Equal(4, reparsedList.Count);
        Assert.Equal(42L, reparsedList[0]);
        Assert.Equal("hello", reparsedList[1]);
        Assert.True((bool)reparsedList[2]!);
        Assert.Null(reparsedList[3]);
    }

    // ========================================
    // Round-Trip Test (1 test)
    // ========================================

    [Fact]
    public void RoundTrip_ComplexObjectWithArrays_PreservesData()
    {
        // Arrange
        const string inputGbln = @"company{
            name<s64>(Tech Corp)
            employees<u16>(150)
            departments[
                {
                    name<s32>(Engineering)
                    headcount<u8>(80)
                }
                {
                    name<s32>(Sales)
                    headcount<u8>(40)
                }
            ]
        }";

        // Parse
        var data = Parser.Parse(inputGbln);
        var dict = Assert.IsType<Dictionary<string, object?>>(data);

        Assert.Equal("Tech Corp", dict["name"]);
        Assert.Equal(150L, dict["employees"]);

        var departments = Assert.IsType<List<object?>>(dict["departments"]);
        Assert.Equal(2, departments.Count);

        var dept1 = Assert.IsType<Dictionary<string, object?>>(departments[0]);
        Assert.Equal("Engineering", dept1["name"]);
        Assert.Equal(80L, dept1["headcount"]);

        // Serialize
        var outputGbln = Serialiser.Serialise(data);
        Assert.NotNull(outputGbln);

        // Reparse
        var reparsed = Parser.Parse(outputGbln);
        var reparsedDict = Assert.IsType<Dictionary<string, object?>>(reparsed);

        Assert.Equal("Tech Corp", reparsedDict["name"]);
        Assert.Equal(150L, reparsedDict["employees"]);

        var reparsedDepts = Assert.IsType<List<object?>>(reparsedDict["departments"]);
        Assert.Equal(2, reparsedDepts.Count);
    }
}
