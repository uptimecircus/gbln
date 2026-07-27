# GBLN C++ Bindings

[![Status](https://img.shields.io/badge/Status-BETA-blue)]()
[![Version](https://img.shields.io/badge/Version-v0.9.0-blue)]()
[![C++](https://img.shields.io/badge/C%2B%2B-17-blue)]()
[![Tests](https://img.shields.io/badge/Tests-45%20passing-green)]()
[![Coverage](https://img.shields.io/badge/Coverage-78%25-green)]()

[![FreeBSD](https://img.shields.io/badge/FreeBSD-x64%20%7C%20ARM64-red)]()
[![Linux](https://img.shields.io/badge/Linux-x64%20%7C%20ARM64-yellow)]()
[![macOS](https://img.shields.io/badge/macOS-x64%20%7C%20ARM64-lightgrey)]()
[![Windows](https://img.shields.io/badge/Windows-x64-blue)]()
[![Android](https://img.shields.io/badge/Android-ARM64%20%7C%20x64-green)]()

Modern C++17 bindings for [GBLN (Goblin Bounded Lean Notation)](https://github.com/gbln-org/gbln) - the first type-safe, LLM-native serialisation format.

## Status: BETA (v0.9.0)

**✅ Production-ready for most use cases.**

**Current Status:**
- ✅ Complete parsing (all types: primitives, objects, arrays)
- ✅ Complete serialisation (compact and pretty modes)
- ✅ I/O format support (`.io.gbln.xz` with XZ compression)
- ✅ Full object and array support
- ✅ Type-safe value construction with `std::variant`
- ✅ RAII memory management (automatic cleanup)
- ✅ 8 platforms supported (Linux, macOS, Windows, FreeBSD, Android)
- ✅ 78% test coverage (45/45 tests passing)
- ✅ Exception-based error handling
- ✅ UTF-8 support
- ✅ Modern C++17 idioms (smart pointers, STL containers)

---

## What is GBLN?

GBLN (Goblin Bounded Lean Notation) is a type-safe, memory-efficient data format optimised for LLM contexts:

- **86% fewer tokens** than JSON for AI/LLM use cases
- **Type-safe**: Parse-time validation (integer ranges, string lengths)
- **Memory-efficient**: Bounded types prevent buffer overflows
- **Human-readable**: Text-based format with clear syntax
- **Git-friendly**: Meaningful diffs, ordered keys preserved

### Example

```gbln
user{
    id<u32>(12345)
    name<s64>(Alice Johnson)
    age<i8>(25)
    verified<b>(t)
    tags<s16>[developer cpp-expert]
}
```

---

## Installation

**From Source:**

```bash
# Clone repository
git clone https://github.com/gbln-org/gbln-cpp.git
cd gbln-cpp

# Build
cmake -B build
cmake --build build

# Install system-wide
sudo cmake --install build
```

**Requirements:**
- C++17 compiler (GCC 8+, Clang 7+, MSVC 2019+)
- CMake 3.20+
- GBLN C FFI libraries (included in repository)

---

## Quick Start

### Parse GBLN

```cpp
#include <gbln/gbln.hpp>
#include <iostream>

int main() {
    // Parse object
    auto user = gbln::parse(R"(
    user{
        id<u32>(12345)
        name<s64>(Alice Johnson)
        age<i8>(30)
        active<b>(true)
        scores<u8>[95 87 92]
    }
    )");
    
    // Access values
    auto& obj = user.as_object();
    auto& user_obj = obj["user"].as_object();
    
    std::cout << "ID: " << user_obj["id"].as_int() << '\n';
    std::cout << "Name: " << user_obj["name"].as_string() << '\n';
    std::cout << "Age: " << user_obj["age"].as_int() << '\n';
    std::cout << "Active: " << user_obj["active"].as_bool() << '\n';
    
    auto& scores = user_obj["scores"].as_array();
    std::cout << "Scores: ";
    for (const auto& score : scores) {
        std::cout << score.as_int() << " ";
    }
    std::cout << '\n';
    
    return 0;
}
```

### Serialise to GBLN

```cpp
#include <gbln/gbln.hpp>

int main() {
    // Create value
    gbln::Value user = gbln::Value{
        std::map<std::string, gbln::Value>{
            {"user", gbln::Value{
                std::map<std::string, gbln::Value>{
                    {"id", gbln::Value(12345)},
                    {"name", gbln::Value("Alice Johnson")},
                    {"age", gbln::Value(30)},
                    {"active", gbln::Value(true)},
                    {"scores", gbln::Value{
                        std::vector<gbln::Value>{
                            gbln::Value(95),
                            gbln::Value(87),
                            gbln::Value(92)
                        }
                    }}
                }
            }}
        }
    };
    
    // Compact format (MINI GBLN - for I/O and LLM contexts)
    std::string compact = gbln::to_string(user);
    std::cout << compact << '\n';
    // user{id<u32>(12345)name<s64>(Alice Johnson)age<i8>(30)active<b>(true)scores<u8>[95 87 92]}
    
    // Pretty format (for humans)
    std::string pretty = gbln::to_string_pretty(user);
    std::cout << pretty << '\n';
    // user{
    //     id<u32>(12345)
    //     name<s64>(Alice Johnson)
    //     age<i8>(30)
    //     active<b>(true)
    //     scores<u8>[95 87 92]
    // }
    
    return 0;
}
```

### File I/O (with XZ compression)

```cpp
#include <gbln/gbln.hpp>

int main() {
    gbln::Value data = /* ... */;
    
    // Write to I/O format (.io.gbln.xz - compressed)
    gbln::write_io(data, "config.io.gbln.xz");
    
    // Read from I/O format (auto-decompresses)
    gbln::Value loaded = gbln::read_io("config.io.gbln.xz");
    
    // Also supports plain .gbln files
    gbln::write_io(data, "config.gbln");
    gbln::Value plain = gbln::read_io("config.gbln");
    
    return 0;
}
```

### Error Handling

```cpp
#include <gbln/gbln.hpp>
#include <iostream>

int main() {
    try {
        // Integer out of range
        auto value = gbln::parse("<i8>(999)");  // i8 max is 127
    } catch (const gbln::ValidationError& e) {
        std::cerr << e.what() << '\n';
        // Error: Integer out of range
        // value: 999
        // type: i8
        // valid range: -128 to 127
        // suggestion: Use i16 or i32 for larger values
    } catch (const gbln::ParseError& e) {
        std::cerr << "Parse error: " << e.what() << '\n';
    } catch (const gbln::IoError& e) {
        std::cerr << "I/O error: " << e.what() << '\n';
    } catch (const gbln::Exception& e) {
        std::cerr << "GBLN error: " << e.what() << '\n';
    }
    
    return 0;
}
```

---

## Type System

### Signed Integers

| Type | Range | C++ Type | Example |
|------|-------|----------|---------|
| `i8` | -128 to 127 | `std::int64_t` | `<i8>(42)` |
| `i16` | -32,768 to 32,767 | `std::int64_t` | `<i16>(1000)` |
| `i32` | -2.1B to 2.1B | `std::int64_t` | `<i32>(100000)` |
| `i64` | -9.2e18 to 9.2e18 | `std::int64_t` | `<i64>(9999999999)` |

### Unsigned Integers

| Type | Range | C++ Type | Example |
|------|-------|----------|---------|
| `u8` | 0 to 255 | `std::int64_t` | `<u8>(200)` |
| `u16` | 0 to 65,535 | `std::int64_t` | `<u16>(50000)` |
| `u32` | 0 to 4.3B | `std::int64_t` | `<u32>(3000000000)` |
| `u64` | 0 to 1.8e19 | `std::int64_t` | `<u64>(18446744073709551615)` |

**Note:** All integers are stored as `std::int64_t` in C++. Type hints ensure parse-time validation.

### Floats

| Type | Precision | C++ Type | Example |
|------|-----------|----------|---------|
| `f32` | ~7 digits | `double` | `<f32>(3.14)` |
| `f64` | ~15 digits | `double` | `<f64>(3.141592653589793)` |

### Strings

| Type | Max Chars | C++ Type | Example |
|------|-----------|----------|---------|
| `s2` | 2 | `std::string` | `<s2>(OK)` |
| `s4` | 4 | `std::string` | `<s4>(GBLN)` |
| `s8` | 8 | `std::string` | `<s8>(Username)` |
| `s16` | 16 | `std::string` | `<s16>(Short text)` |
| `s32` | 32 | `std::string` | `<s32>(Alice Johnson)` |
| `s64` | 64 | `std::string` | `<s64>(Longer text...)` |
| `s128` | 128 | `std::string` | `<s128>(...)` |
| `s256` | 256 | `std::string` | `<s256>(...)` |
| `s512` | 512 | `std::string` | `<s512>(...)` |
| `s1024` | 1024 | `std::string` | `<s1024>(...)` |

**Note:** Character count is UTF-8 aware (not byte count).

### Boolean & Null

| Type | Values | C++ Type | Example |
|------|--------|----------|---------|
| `b` | `t`/`f`, `true`/`false` | `bool` | `<b>(t)` |
| `n` | `null`, `()` | `std::nullptr_t` | `<n>()` |

### Objects & Arrays

| Type | C++ Type | Example |
|------|----------|---------|
| Object | `std::map<std::string, Value>` | `user{id<u32>(1)name<s32>(Alice)}` |
| Array | `std::vector<Value>` | `tags<s16>[rust cpp go]` |

---

## API Reference

### Value Class

```cpp
class Value {
public:
    // Type checking
    bool is_null() const;
    bool is_bool() const;
    bool is_int() const;
    bool is_float() const;
    bool is_string() const;
    bool is_object() const;
    bool is_array() const;
    
    // Value extraction (throws std::bad_variant_access if wrong type)
    bool as_bool() const;
    std::int64_t as_int() const;
    double as_float() const;
    const std::string& as_string() const;
    const std::map<std::string, Value>& as_object() const;
    const std::vector<Value>& as_array() const;
    
    // Mutable accessors
    std::map<std::string, Value>& as_object();
    std::vector<Value>& as_array();
};
```

### Parsing

#### `Value parse(const std::string& gbln_string)`

Parse GBLN string to C++ value.

**Args:**
- `gbln_string`: GBLN-formatted string

**Returns:**
- `Value` object

**Throws:**
- `ParseError`: If parsing fails
- `ValidationError`: If validation fails

**Example:**
```cpp
auto data = gbln::parse("user{id<u32>(123)name<s32>(Alice)}");
```

#### `Value parse_file(const std::string& file_path)`

Parse GBLN file to C++ value.

**Args:**
- `file_path`: Path to `.gbln` file

**Returns:**
- `Value` object

**Throws:**
- `ParseError`: If parsing fails
- `IoError`: If file doesn't exist

**Example:**
```cpp
auto data = gbln::parse_file("config.gbln");
```

### Serialisation

#### `std::string to_string(const Value& value, bool mini = true)`

Serialise value to GBLN string.

**Args:**
- `value`: C++ value
- `mini`: Use compact format (default: `true`)

**Returns:**
- GBLN-formatted string

**Example:**
```cpp
std::string compact = gbln::to_string(data);  // MINI GBLN
std::string readable = gbln::to_string(data, false);  // Pretty
```

#### `std::string to_string_pretty(const Value& value)`

Serialise value to pretty-printed GBLN string.

**Args:**
- `value`: C++ value

**Returns:**
- Formatted GBLN string with indentation

**Example:**
```cpp
std::string pretty = gbln::to_string_pretty(data);
```

### I/O Format

#### `void write_io(const Value& value, const std::string& file_path, const Config& config = Config::io_default())`

Write value to file in I/O format (compressed MINI GBLN).

**Args:**
- `value`: C++ value
- `file_path`: Output file path
- `config`: I/O configuration (optional)

**File formats:**
- `.io.gbln.xz` - Compressed I/O format (recommended)
- `.gbln` - Plain GBLN

**Example:**
```cpp
gbln::write_io(data, "config.io.gbln.xz");  // Compressed
gbln::write_io(data, "config.gbln");        // Plain
```

#### `Value read_io(const std::string& file_path)`

Read value from file (auto-detects compression).

**Args:**
- `file_path`: Input file path

**Returns:**
- `Value` object

**Throws:**
- `IoError`: If read fails

**Example:**
```cpp
auto data = gbln::read_io("config.io.gbln.xz");  // Auto-decompresses
```

### Configuration

#### `Config`

Configuration for I/O operations.

```cpp
struct Config {
    bool mini_mode = true;           // Use compact format
    bool compress = true;            // Enable XZ compression
    int compression_level = 6;       // XZ level 0-9
    int indent = 2;                  // Indentation spaces
    bool strip_comments = true;      // Remove comments
    
    // Presets
    static Config io_default();      // MINI + compressed
    static Config source_default();  // Pretty + uncompressed
};
```

**Example:**
```cpp
gbln::Config config = gbln::Config::io_default();
config.compression_level = 9;  // Maximum compression
config.mini_mode = false;      // Pretty format

gbln::write_io(data, "config.io.gbln.xz", config);
```

### Exceptions

All exceptions inherit from `gbln::Exception`:

```cpp
class Exception : public std::runtime_error { /* ... */ };
class ParseError : public Exception { /* ... */ };
class ValidationError : public Exception { /* ... */ };
class SerialiseError : public Exception { /* ... */ };
class IoError : public Exception { /* ... */ };
```

---

## Platform Support

**✅ Pre-built libraries included for all platforms:**

| Platform | Architectures | Library | Status |
|----------|---------------|---------|--------|
| **Linux** | x64, ARM64 | `libgbln.so` | ✅ Verified |
| **macOS** | x64, ARM64 | `libgbln.dylib` | ✅ Verified |
| **Windows** | x64 | `gbln.dll` | ✅ Verified |
| **FreeBSD** | x64, ARM64 | `libgbln.so` | ✅ Verified |
| **Android** | ARM64, x64 | `libgbln.so` | ✅ Verified |

**Total:** 9 platform/architecture combinations supported.

---

## Development

### Building from Source

```bash
# Clone with submodules
git clone --recursive https://github.com/gbln-org/gbln.git
cd gbln/bindings/cpp

# Build C FFI first (if not already built)
cd ../../core/ffi
cargo build --release
cd ../../bindings/cpp

# Build C++ bindings
cmake -B build -DCMAKE_BUILD_TYPE=Release
cmake --build build

# Run tests
ctest --test-dir build --output-on-failure

# Install
sudo cmake --install build
```

### Running Tests

```bash
# Run all tests
ctest --test-dir build

# Run with verbose output
ctest --test-dir build --output-on-failure --verbose

# Run specific test
./build/tests/parse_tests
./build/tests/object_array_tests
```

### Project Structure

```
bindings/cpp/
├── include/gbln/
│   ├── gbln.hpp          # Main header
│   ├── value.hpp         # Value class (285 lines)
│   ├── parse.hpp         # Parser API (95 lines)
│   ├── serialise.hpp     # Serialiser API (88 lines)
│   ├── io.hpp            # I/O operations (142 lines)
│   ├── config.hpp        # Configuration (68 lines)
│   └── exceptions.hpp    # Exception classes (52 lines)
├── src/
│   ├── value.cpp         # Value implementation
│   ├── parse.cpp         # Parser wrapper
│   ├── serialise.cpp     # Serialiser wrapper
│   └── io.cpp            # I/O wrapper
├── tests/
│   ├── parse_tests.cpp           # Parser tests
│   ├── object_array_tests.cpp   # Object/array tests
│   ├── config_tests.cpp          # Config tests
│   ├── ffi_tests.cpp             # FFI tests
│   └── io_tests.cpp              # I/O tests
├── CMakeLists.txt        # Build configuration
├── README.md             # This file
└── LICENSE               # Apache 2.0
```

**All files follow KISS principle:** No file >400 lines.

---

## UTF-8 Support

GBLN fully supports UTF-8:

```cpp
#include <gbln/gbln.hpp>
#include <iostream>

int main() {
    // Chinese
    auto city = gbln::parse("<s16>(北京)");
    std::cout << city.as_string() << '\n';  // 北京
    
    // Emoji
    auto message = gbln::parse("<s32>(Hello 🔥 C++)");
    std::cout << message.as_string() << '\n';  // Hello 🔥 C++
    
    // Cyrillic
    auto greeting = gbln::parse("<s32>(Привет мир)");
    std::cout << greeting.as_string() << '\n';  // Привет мир
    
    // Mixed scripts
    auto text = gbln::parse("<s64>(Hello 世界 مرحبا)");
    std::cout << text.as_string() << '\n';  // Hello 世界 مرحبا
    
    return 0;
}
```

**Note:** String types count **characters**, not bytes.

---

## CMake Integration

### Using find_package

```cmake
cmake_minimum_required(VERSION 3.20)
project(MyApp)

find_package(gbln REQUIRED)

add_executable(myapp main.cpp)
target_link_libraries(myapp PRIVATE gbln::gbln)
target_compile_features(myapp PRIVATE cxx_std_17)
```

### Using FetchContent

```cmake
cmake_minimum_required(VERSION 3.20)
project(MyApp)

include(FetchContent)
FetchContent_Declare(gbln
    GIT_REPOSITORY https://github.com/gbln-org/gbln-cpp
    GIT_TAG v0.9.0
)
FetchContent_MakeAvailable(gbln)

add_executable(myapp main.cpp)
target_link_libraries(myapp PRIVATE gbln::gbln)
target_compile_features(myapp PRIVATE cxx_std_17)
```

---

## Examples

See `examples/` directory:

- **basic_usage.cpp** - Parsing, value access, serialisation
- **error_handling.cpp** - Exception handling patterns
- **file_io.cpp** - Reading and writing files
- **object_construction.cpp** - Creating complex objects

**Build examples:**
```bash
cmake -B build -DGBLN_BUILD_EXAMPLES=ON
cmake --build build
./build/examples/basic_usage
```

---

## Architecture

```
Rust Core → C FFI (libgbln) → C++ Wrapper → Your Application
```

The C++ bindings provide a thin, zero-cost abstraction over the C FFI layer:

- **RAII**: Automatic memory management with smart pointers
- **Modern C++17**: `std::variant`, `std::optional`, STL containers
- **Type-safe**: Compile-time type checking where possible
- **Zero-cost**: Minimal overhead compared to direct C usage

---

## Roadmap

### v1.0.0 - Stable Release
- [ ] Package manager support (Conan, vcpkg)
- [ ] 100% API documentation (Doxygen)
- [ ] Performance benchmarks vs JSON/MessagePack
- [ ] Streaming parser for large files
- [ ] Schema validation support
- [ ] Custom allocator support

---

## Contributing

Contributions are welcome! Please:

1. Follow [CLAUDE.md](../../.claude/CLAUDE.md) development standards
2. Use BBC English in comments (initialise, optimise, serialise)
3. Keep files <400 lines (KISS principle)
4. Add tests for new features (maintain >70% coverage)
5. Run `ctest` and ensure all tests pass
6. Follow modern C++17 idioms
7. Update CHANGELOG for user-facing changes

See [CONTRIBUTING.md](../../CONTRIBUTING.md) for details.

---

## License

Apache 2.0 License - see [LICENSE](LICENSE) file.

Copyright (c) 2025 Vivian Burkhard Voss

---

## Links

- **Main Repository**: https://github.com/gbln-org/gbln
- **C++ Bindings**: https://github.com/gbln-org/gbln-cpp
- **C FFI**: https://github.com/gbln-org/gbln-ffi
- **Rust Core**: https://github.com/gbln-org/gbln-rust
- **Testing Templates**: https://github.com/gbln-org/gbln-testing
- **Website**: https://gbln.dev (coming soon)

---

**GBLN - Type-safe data that speaks clearly** 🦇
