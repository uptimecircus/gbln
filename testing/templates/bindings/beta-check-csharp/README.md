# GBLN C# BETA Test Templates

**Status**: FS-ENABLED  
**Total Tests**: 45  
**Framework**: xUnit (or NUnit)

## Adaptation from Python Template

### Test Structure

```csharp
using Xunit;
using GBLN;

namespace GBLN.Tests
{
    public class ParseTests
    {
        [Fact]
        public void TestParseIntegerI32()
        {
            var result = Gbln.Parse("<i32>(42)");
            var value = ((Dictionary<string, object>)result).Values.First();
            Assert.Equal(42L, value);
        }
    }
}
```

### Key Differences

- **Framework**: xUnit (`[Fact]`) or NUnit (`[Test]`)
- **Assertions**: `Assert.Equal(expected, actual)`
- **Error Handling**: `Assert.Throws<Exception>(() => ...)`
- **Types**: `long` for integers, `double` for floats, `object` for mixed
- **Null**: Use `null`
- **Collections**: `Dictionary<string, object>`, `List<object>`

### File Organization

```
Tests/
├── ParseTests.cs (24 tests)
├── ObjectArrayTests.cs (13 tests)
├── ConfigTests.cs (7 tests)
├── FfiTests.cs (4 tests)
└── IoTests.cs (6 tests)
```

### Running Tests

```bash
dotnet test
dotnet test --logger "console;verbosity=detailed"
```

## Test Template Pattern

```csharp
[Fact]
public void TestParseString()
{
    var result = Gbln.Parse("<s32>(Hello World)");
    var value = ((Dictionary<string, object>)result).Values.First();
    Assert.Equal("Hello World", value);
}

[Fact]
public void TestParseInvalidSyntax()
{
    Assert.Throws<ParseException>(() => Gbln.Parse("<i32>(invalid)"));
}

[Fact]
public void TestGeneralFunction()
{
    var input = @"
        user{
            id<u32>(12345)
            name<s64>(Alice Johnson)
        }";
    // ... test logic
}
```

## TODO for Implementation

1. Copy Python template structure
2. Convert pytest to xUnit/NUnit format
3. Adapt assertions (assert → Assert.*)
4. Handle C# type system (long, double, string, bool, null)
5. Use System.IO for file operations
6. Run `dotnet test` with coverage (coverlet)
