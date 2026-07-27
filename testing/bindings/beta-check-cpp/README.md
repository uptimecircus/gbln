# GBLN C++ BETA Test Templates

**Status**: FS-ENABLED  
**Total Tests**: 45  
**Framework**: Google Test

## Adaptation from Python Template

### Test Structure

```cpp
#include <gtest/gtest.h>
#include <gbln/parser.hpp>

TEST(ParseTest, ParseIntegerI32) {
    auto result = gbln::parse("<i32>(42)");
    auto value = std::get<int64_t>(result);
    EXPECT_EQ(42, value);
}
```

### Key Differences

- **Framework**: Google Test (`TEST(Suite, Name)`)
- **Assertions**: `EXPECT_EQ(expected, actual)`, `ASSERT_EQ`
- **Error Handling**: `EXPECT_THROW(code, gbln::parse_error)`
- **Types**: `int64_t`, `double`, `std::string`, `bool`, `nullptr`
- **Variant**: Use `std::variant` for mixed types
- **Optional**: Use `std::optional` for nullable values

### File Organization

```
tests/
├── parse_test.cpp (24 tests)
├── object_array_test.cpp (13 tests)
├── config_test.cpp (7 tests)
├── ffi_test.cpp (4 tests)
└── io_test.cpp (6 tests)
```

### Running Tests

```bash
mkdir build && cd build
cmake ..
make
./gbln_tests
```

## Test Template Pattern

```cpp
TEST(ParseTest, ParseString) {
    auto result = gbln::parse("<s32>(Hello World)");
    auto value = std::get<std::string>(result);
    EXPECT_EQ("Hello World", value);
}

TEST(ParseTest, ParseInvalidSyntax) {
    EXPECT_THROW(gbln::parse("<i32>(invalid)"), gbln::parse_error);
}

TEST(ParseTest, GeneralFunction) {
    const char* input = R"(
        user{
            id<u32>(12345)
            name<s64>(Alice Johnson)
        }
    )";
    // ... test logic
}
```

## TODO for Implementation

1. Copy Python template structure
2. Convert pytest to Google Test format
3. Adapt assertions (assert → EXPECT_*)
4. Handle C++ type system (std::variant, std::optional)
5. Use `<fstream>` for I/O tests
6. Run with `--gtest_output=xml` for coverage integration
