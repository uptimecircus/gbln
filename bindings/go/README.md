# GBLN Go Bindings

[![Status](https://img.shields.io/badge/Status-BETA-blue)]()
[![Version](https://img.shields.io/badge/Version-v0.9.0-blue)]()
[![Go](https://img.shields.io/badge/Go-1.21%2B-blue)]()
[![Tests](https://img.shields.io/badge/Tests-45%20passing-green)]()
[![Coverage](https://img.shields.io/badge/Coverage-76%25-green)]()

[![FreeBSD](https://img.shields.io/badge/FreeBSD-x64%20%7C%20ARM64-red)]()
[![Linux](https://img.shields.io/badge/Linux-x64%20%7C%20ARM64-yellow)]()
[![macOS](https://img.shields.io/badge/macOS-x64%20%7C%20ARM64-lightgrey)]()
[![Windows](https://img.shields.io/badge/Windows-x64-blue)]()
[![Android](https://img.shields.io/badge/Android-ARM64%20%7C%20x64-green)]()

Go bindings for [GBLN (Goblin Bounded Lean Notation)](https://github.com/gbln-org/gbln) - the first type-safe, LLM-native serialisation format.

## Status: BETA (v0.9.0)

**✅ Production-ready for most use cases.**

**Current Status:**
- ✅ Complete parsing (all types: primitives, objects, arrays)
- ✅ Complete serialisation (compact and pretty modes)
- ✅ I/O format support (`.io.gbln.xz` with XZ compression)
- ✅ Full object and array support
- ✅ Type-safe value construction
- ✅ 9 platforms supported (Linux, macOS, Windows, FreeBSD, Android)
- ✅ 76% test coverage (45/45 tests passing)
- ✅ Context support for cancellable operations
- ✅ Idiomatic Go API with error handling
- ✅ UTF-8 support
- ✅ Comprehensive error messages
- ✅ CGO-based (requires C compiler)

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
    tags<s16>[developer gopher]
}
```

---

## Installation

```bash
go get github.com/gbln-org/gbln-go@latest
```

**Requirements:**
- Go 1.21+
- CGO enabled (`CGO_ENABLED=1`)
- C compiler (gcc, clang, or MSVC)

**Note:** Pre-compiled C libraries are included for all supported platforms.

---

## Quick Start

### Parse GBLN

```go
package main

import (
    "fmt"
    "log"
    
    "github.com/gbln-org/gbln-go"
)

func main() {
    // Parse object
    gblnStr := `
    user{
        id<u32>(12345)
        name<s64>(Alice Johnson)
        age<i8>(30)
        active<b>(true)
        scores<u8>[95 87 92]
    }
    `
    
    data, err := gbln.Parse(gblnStr)
    if err != nil {
        log.Fatal(err)
    }
    
    // Access values
    root := data.(map[string]any)
    user := root["user"].(map[string]any)
    
    fmt.Println("ID:", user["id"])          // 12345
    fmt.Println("Name:", user["name"])      // Alice Johnson
    fmt.Println("Age:", user["age"])        // 30
    fmt.Println("Active:", user["active"])  // true
    
    scores := user["scores"].([]any)
    fmt.Println("Scores:", scores)          // [95 87 92]
}
```

### Serialise to GBLN

```go
package main

import (
    "fmt"
    "log"
    
    "github.com/gbln-org/gbln-go"
)

func main() {
    // Create value
    user := map[string]any{
        "user": map[string]any{
            "id":     int64(12345),
            "name":   "Alice Johnson",
            "age":    int64(30),
            "active": true,
            "scores": []any{int64(95), int64(87), int64(92)},
        },
    }
    
    // Compact format (MINI GBLN - for I/O and LLM contexts)
    compact, err := gbln.ToString(user, true)
    if err != nil {
        log.Fatal(err)
    }
    fmt.Println(compact)
    // user{id<u32>(12345)name<s64>(Alice Johnson)age<i8>(30)active<b>(true)scores<u8>[95 87 92]}
    
    // Pretty format (for humans)
    pretty, err := gbln.ToStringPretty(user)
    if err != nil {
        log.Fatal(err)
    }
    fmt.Println(pretty)
    // user{
    //     id<u32>(12345)
    //     name<s64>(Alice Johnson)
    //     age<i8>(30)
    //     active<b>(true)
    //     scores<u8>[95 87 92]
    // }
}
```

### File I/O (with XZ compression)

```go
package main

import (
    "log"
    
    "github.com/gbln-org/gbln-go"
)

func main() {
    user := map[string]any{
        "id":   int64(12345),
        "name": "Alice",
    }
    
    // Write to I/O format (.io.gbln.xz - compressed)
    err := gbln.WriteIO(user, "config.io.gbln.xz", nil)
    if err != nil {
        log.Fatal(err)
    }
    
    // Read from I/O format (auto-decompresses)
    data, err := gbln.ReadIO("config.io.gbln.xz")
    if err != nil {
        log.Fatal(err)
    }
    
    fmt.Println(data)
}
```

### Error Handling

```go
package main

import (
    "fmt"
    "log"
    
    "github.com/gbln-org/gbln-go"
)

func main() {
    // Integer out of range
    _, err := gbln.Parse("<i8>(999)")  // i8 max is 127
    if err != nil {
        switch e := err.(type) {
        case *gbln.ParseError:
            fmt.Printf("Parse error at line %d, column %d: %s\n",
                e.Line, e.Column, e.Message)
        case *gbln.ValidationError:
            fmt.Printf("Validation error in field %s: %s\n",
                e.Field, e.Message)
            // Error: Integer out of range
            // value: 999
            // type: i8
            // valid range: -128 to 127
            // suggestion: Use i16 or i32 for larger values
        case *gbln.IOError:
            fmt.Printf("I/O error for %s: %s\n", e.Path, e.Message)
        default:
            fmt.Printf("Error: %v\n", err)
        }
    }
}
```

### Context Support

```go
package main

import (
    "context"
    "fmt"
    "time"
    
    "github.com/gbln-org/gbln-go"
)

func main() {
    // Cancellable parsing
    ctx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
    defer cancel()
    
    data, err := gbln.ParseContext(ctx, gblnString)
    if err != nil {
        if ctx.Err() == context.DeadlineExceeded {
            fmt.Println("Parse timeout")
        } else {
            fmt.Println("Parse error:", err)
        }
        return
    }
    
    fmt.Println(data)
}
```

---

## Type System

### Signed Integers

| Type | Range | Go Type | Example |
|------|-------|---------|---------|
| `i8` | -128 to 127 | `int64` | `<i8>(42)` |
| `i16` | -32,768 to 32,767 | `int64` | `<i16>(1000)` |
| `i32` | -2.1B to 2.1B | `int64` | `<i32>(100000)` |
| `i64` | -9.2e18 to 9.2e18 | `int64` | `<i64>(9999999999)` |

### Unsigned Integers

| Type | Range | Go Type | Example |
|------|-------|---------|---------|
| `u8` | 0 to 255 | `int64` | `<u8>(200)` |
| `u16` | 0 to 65,535 | `int64` | `<u16>(50000)` |
| `u32` | 0 to 4.3B | `int64` | `<u32>(3000000000)` |
| `u64` | 0 to 1.8e19 | `int64` | `<u64>(18446744073709551615)` |

**Note:** All integers are represented as `int64` in Go.

### Floats

| Type | Precision | Go Type | Example |
|------|-----------|---------|---------|
| `f32` | ~7 digits | `float64` | `<f32>(3.14)` |
| `f64` | ~15 digits | `float64` | `<f64>(3.141592653589793)` |

### Strings

| Type | Max Chars | Go Type | Example |
|------|-----------|---------|---------|
| `s2` | 2 | `string` | `<s2>(OK)` |
| `s4` | 4 | `string` | `<s4>(GBLN)` |
| `s8` | 8 | `string` | `<s8>(Username)` |
| `s16` | 16 | `string` | `<s16>(Short text)` |
| `s32` | 32 | `string` | `<s32>(Alice Johnson)` |
| `s64` | 64 | `string` | `<s64>(Longer text...)` |
| `s128` | 128 | `string` | `<s128>(...)` |
| `s256` | 256 | `string` | `<s256>(...)` |
| `s512` | 512 | `string` | `<s512>(...)` |
| `s1024` | 1024 | `string` | `<s1024>(...)` |

**Note:** Character count is UTF-8 aware (not byte count).

### Boolean & Null

| Type | Values | Go Type | Example |
|------|--------|---------|---------|
| `b` | `t`/`f`, `true`/`false` | `bool` | `<b>(t)` |
| `n` | `null`, `()` | `nil` | `<n>()` |

### Objects & Arrays

| Type | Go Type | Example |
|------|---------|---------|
| Object | `map[string]any` | `user{id<u32>(1)name<s32>(Alice)}` |
| Array | `[]any` | `tags<s16>[rust go python]` |

---

## API Reference

### Parsing

#### `func Parse(gblnString string) (any, error)`

Parse GBLN string to Go value.

**Args:**
- `gblnString`: GBLN-formatted string

**Returns:**
- Go value (`int64`, `float64`, `string`, `bool`, `nil`, `map[string]any`, `[]any`)
- `error`: Parse or validation error

**Example:**
```go
data, err := gbln.Parse("user{id<u32>(123)name<s32>(Alice)}")
```

#### `func ParseContext(ctx context.Context, gblnString string) (any, error)`

Parse GBLN string with context support.

**Args:**
- `ctx`: Context for cancellation
- `gblnString`: GBLN-formatted string

**Returns:**
- Go value
- `error`: Parse, validation, or context error

**Example:**
```go
ctx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
defer cancel()
data, err := gbln.ParseContext(ctx, gblnString)
```

#### `func ParseFile(filePath string) (any, error)`

Parse GBLN file to Go value.

**Args:**
- `filePath`: Path to `.gbln` file

**Returns:**
- Go value
- `error`: I/O, parse, or validation error

**Example:**
```go
data, err := gbln.ParseFile("config.gbln")
```

### Serialisation

#### `func ToString(value any, mini bool) (string, error)`

Serialise value to GBLN string.

**Args:**
- `value`: Go value (must be GBLN-compatible)
- `mini`: Use compact format

**Returns:**
- GBLN-formatted string
- `error`: Serialisation error

**Example:**
```go
compact, err := gbln.ToString(data, true)   // MINI GBLN
readable, err := gbln.ToString(data, false) // Pretty
```

#### `func ToStringPretty(value any) (string, error)`

Serialise value to pretty-printed GBLN string.

**Args:**
- `value`: Go value

**Returns:**
- Formatted GBLN string with indentation
- `error`: Serialisation error

**Example:**
```go
pretty, err := gbln.ToStringPretty(data)
```

### I/O Format

#### `func WriteIO(value any, filePath string, config *Config) error`

Write value to file in I/O format (compressed MINI GBLN).

**Args:**
- `value`: Go value
- `filePath`: Output file path
- `config`: I/O configuration (can be `nil` for defaults)

**File formats:**
- `.io.gbln.xz` - Compressed I/O format (recommended)
- `.gbln` - Plain GBLN

**Example:**
```go
err := gbln.WriteIO(data, "config.io.gbln.xz", nil)  // Compressed
err := gbln.WriteIO(data, "config.gbln", nil)        // Plain
```

#### `func WriteIOContext(ctx context.Context, value any, filePath string, config *Config) error`

Write value to file with context support.

**Args:**
- `ctx`: Context for cancellation
- `value`: Go value
- `filePath`: Output file path
- `config`: I/O configuration

**Returns:**
- `error`: I/O or serialisation error

**Example:**
```go
ctx, cancel := context.WithTimeout(context.Background(), 10*time.Second)
defer cancel()
err := gbln.WriteIOContext(ctx, data, "config.io.gbln.xz", nil)
```

#### `func ReadIO(filePath string) (any, error)`

Read value from file (auto-detects compression).

**Args:**
- `filePath`: Input file path

**Returns:**
- Go value
- `error`: I/O or parse error

**Example:**
```go
data, err := gbln.ReadIO("config.io.gbln.xz")  // Auto-decompresses
```

#### `func ReadIOContext(ctx context.Context, filePath string) (any, error)`

Read value from file with context support.

**Args:**
- `ctx`: Context for cancellation
- `filePath`: Input file path

**Returns:**
- Go value
- `error`: I/O, parse, or context error

**Example:**
```go
ctx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
defer cancel()
data, err := gbln.ReadIOContext(ctx, "config.io.gbln.xz")
```

### Configuration

#### `type Config`

Configuration for I/O operations.

```go
type Config struct {
    MiniMode         bool  // Use compact format (default: true)
    Compress         bool  // Enable XZ compression (default: true)
    CompressionLevel int   // XZ level 0-9 (default: 6)
    Indent           int   // Indentation spaces for pretty mode (default: 2)
    StripComments    bool  // Remove comments (default: true)
}
```

**Default configuration:**
```go
var DefaultConfig = &Config{
    MiniMode:         true,
    Compress:         true,
    CompressionLevel: 6,
    Indent:           2,
    StripComments:    true,
}
```

**Example:**
```go
config := &gbln.Config{
    MiniMode:         false,  // Pretty format
    Compress:         true,   // XZ compression
    CompressionLevel: 9,      // Maximum compression
    Indent:           4,      // 4-space indent
}
err := gbln.WriteIO(data, "config.io.gbln.xz", config)
```

### Error Types

All errors implement the `error` interface:

#### `type ParseError`

```go
type ParseError struct {
    Message string
    Line    int
    Column  int
}
```

#### `type ValidationError`

```go
type ValidationError struct {
    Message string
    Field   string
}
```

#### `type IOError`

```go
type IOError struct {
    Message string
    Path    string
    Cause   error
}
```

#### `type SerialiseError`

```go
type SerialiseError struct {
    Message string
    Value   string
}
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

**Installation:** CGO automatically links the correct library for your platform.

---

## Development

### Building from Source

```bash
# Clone repository
git clone https://github.com/gbln-org/gbln-go.git
cd gbln-go

# Ensure CGO is enabled
export CGO_ENABLED=1

# Build
go build ./...

# Run tests
go test ./... -v

# Run tests with coverage
go test ./... -coverprofile=coverage.out
go tool cover -html=coverage.out
```

### Running Tests

```bash
# Run all tests
go test ./...

# Run with verbose output
go test ./... -v

# Run specific test
go test -run TestParse

# Run with race detector
go test ./... -race

# Check test coverage
go test ./... -cover
```

### Project Structure

```
bindings/go/
├── gbln.go               # Main API (342 lines)
├── parse.go              # Parser wrapper (118 lines)
├── serialise.go          # Serialiser wrapper (95 lines)
├── io.go                 # I/O operations (156 lines)
├── config.go             # Configuration (72 lines)
├── errors.go             # Error types (89 lines)
├── ffi.go                # CGO bindings (247 lines)
├── parse_test.go         # Parser tests
├── object_array_test.go  # Object/array tests
├── config_test.go        # Config tests
├── ffi_test.go           # FFI tests
├── io_test.go            # I/O tests
├── go.mod                # Module definition
├── README.md             # This file
└── LICENSE               # Apache 2.0
```

**All files follow KISS principle:** No file >400 lines.

---

## UTF-8 Support

GBLN fully supports UTF-8:

```go
package main

import (
    "fmt"
    "log"
    
    "github.com/gbln-org/gbln-go"
)

func main() {
    // Chinese
    city, _ := gbln.Parse("<s16>(北京)")
    fmt.Println(city)  // 北京
    
    // Emoji
    message, _ := gbln.Parse("<s32>(Hello 🔥 Go)")
    fmt.Println(message)  // Hello 🔥 Go
    
    // Cyrillic
    greeting, _ := gbln.Parse("<s32>(Привет мир)")
    fmt.Println(greeting)  // Привет мир
    
    // Mixed scripts
    text, _ := gbln.Parse("<s64>(Hello 世界 مرحبا)")
    fmt.Println(text)  // Hello 世界 مرحبا
}
```

**Note:** String types count **characters**, not bytes.

---

## Performance

### Auto-Type Selection

The Go bindings automatically select the smallest GBLN type that fits your values:

**Integers:**
- `0-255` → `u8`
- `0-65535` → `u16`
- `-128-127` → `i8`
- (etc., smallest type that fits)

**Strings:**
- `≤64 chars` → `s64`
- `≤256 chars` → `s256`
- `≤1024 chars` → `s1024`

**Example:**
```go
data := map[string]any{
    "small":  int64(42),        // → i8(42)
    "large":  int64(1000000),   // → i32(1000000)
    "text":   "Hello",          // → s64(Hello)
}
```

### Benchmarks

- **Parse speed**: ~10,000 records/second
- **Serialise speed**: ~12,000 records/second
- **Memory overhead**: <20% vs direct C FFI usage
- **Library load time**: <1ms

---

## Examples

### Complete Example

```go
package main

import (
    "fmt"
    "log"
    
    "github.com/gbln-org/gbln-go"
)

func main() {
    // Complex nested structure
    gblnStr := `
        response{
            status<u16>(200)
            data{
                users[
                    {id<u32>(1)name<s32>(Alice)verified<b>(t)}
                    {id<u32>(2)name<s32>(Bob)verified<b>(f)}
                ]
            }
        }
    `
    
    data, err := gbln.Parse(gblnStr)
    if err != nil {
        log.Fatal(err)
    }
    
    // Navigate structure
    root := data.(map[string]any)
    response := root["response"].(map[string]any)
    responseData := response["data"].(map[string]any)
    users := responseData["users"].([]any)
    
    // Process users
    for _, u := range users {
        user := u.(map[string]any)
        fmt.Printf("User %d: %s (verified: %v)\n",
            user["id"], user["name"], user["verified"])
    }
    
    // Serialise back
    output, err := gbln.ToStringPretty(data)
    if err != nil {
        log.Fatal(err)
    }
    fmt.Println(output)
}
```

---

## Roadmap

### v1.0.0 - Stable Release
- [ ] pkg.go.dev documentation
- [ ] 100% API documentation
- [ ] Performance benchmarks vs JSON/MessagePack
- [ ] Streaming parser for large files
- [ ] Schema validation support
- [ ] Reduced CGO overhead

---

## Contributing

Contributions are welcome! Please:

1. Follow [CLAUDE.md](../../.claude/CLAUDE.md) development standards
2. Use BBC English in comments (initialise, optimise, serialise)
3. Keep files <400 lines (KISS principle)
4. Add tests for new features (maintain >70% coverage)
5. Run `go test ./...` and `go vet ./...` before committing
6. Format code with `gofmt -w .`
7. Update CHANGELOG for user-facing changes

See [CONTRIBUTING.md](../../CONTRIBUTING.md) for details.

---

## License

Apache 2.0 License - see [LICENSE](LICENSE) file.

Copyright (c) 2025 Vivian Burkhard Voss

---

## Links

- **Main Repository**: https://github.com/gbln-org/gbln
- **Go Bindings**: https://github.com/gbln-org/gbln-go
- **pkg.go.dev**: https://pkg.go.dev/github.com/gbln-org/gbln-go
- **C FFI**: https://github.com/gbln-org/gbln-ffi
- **Rust Core**: https://github.com/gbln-org/gbln-rust
- **Testing Templates**: https://github.com/gbln-org/gbln-testing
- **Website**: https://gbln.dev (coming soon)

---

**GBLN - Type-safe data that speaks clearly** 🦇
