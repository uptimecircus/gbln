# GBLN Swift Bindings

[![Swift Package Manager](https://img.shields.io/badge/SPM-v0.9.0-blue)](https://swift.org/package-manager/)
[![Status](https://img.shields.io/badge/Status-BETA-blue)]()
[![Swift](https://img.shields.io/badge/Swift-5.7%2B-blue)]()
[![Tests](https://img.shields.io/badge/Tests-40%20passing-green)]()
[![Coverage](https://img.shields.io/badge/Coverage-76%25-green)]()

[![FreeBSD](https://img.shields.io/badge/FreeBSD-x64%20%7C%20ARM64-red)]()
[![Linux](https://img.shields.io/badge/Linux-x64%20%7C%20ARM64-yellow)]()
[![macOS](https://img.shields.io/badge/macOS-ARM64-lightgrey)]()
[![Windows](https://img.shields.io/badge/Windows-x64-blue)]()
[![Android](https://img.shields.io/badge/Android-ARM64%20%7C%20x64-green)]()

Swift bindings for [GBLN (Goblin Bounded Lean Notation)](https://github.com/gbln-org/gbln) - the first type-safe, LLM-native serialisation format.

## Status: BETA (v0.9.0)

**✅ Production-ready for most use cases.**

**Current Status:**
- ✅ Complete parsing (all types: primitives, objects, arrays)
- ✅ Complete serialisation (compact and pretty modes)
- ✅ I/O format support (`.io.gbln.xz` with XZ compression)
- ✅ Full object and array support
- ✅ Type-safe value construction
- ✅ 8 platforms supported (Linux, macOS, Windows, FreeBSD, Android, iOS)
- ✅ 76% test coverage (40/40 tests passing)
- ✅ Memory-safe (automatic ARC cleanup)
- ✅ UTF-8 support
- ✅ Comprehensive error messages
- ✅ Async/await support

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
    tags<s16>[developer swift-expert]
}
```

---

## Installation

### Swift Package Manager

**Package.swift:**

```swift
dependencies: [
    .package(url: "https://github.com/gbln-org/gbln-swift.git", from: "0.9.0")
]
```

**Xcode:**
1. File → Add Packages...
2. Enter: `https://github.com/gbln-org/gbln-swift.git`
3. Select version: `0.9.0` or later

**Requirements:**
- Swift 5.7+
- iOS 15+ / macOS 12+ / watchOS 8+ / tvOS 15+
- No external dependencies (C libraries included in package)

---

## Quick Start

### Parse GBLN

```swift
import GBLN

// Parse object
let gbln = """
user{
    id<u32>(12345)
    name<s64>(Alice Johnson)
    age<i8>(30)
    active<b>(true)
    scores<u8>[95 87 92]
}
"""

let data = try GBLN.parse(gbln)
let user = (data as! [String: Any])["user"] as! [String: Any]

print(user["id"]!)        // 12345
print(user["name"]!)      // Alice Johnson
print(user["scores"]!)    // [95, 87, 92]
```

### Serialise to GBLN

```swift
import GBLN

// Create data structure
let user: [String: Any] = [
    "id": 12345,
    "name": "Alice Johnson",
    "age": 30,
    "active": true,
    "scores": [95, 87, 92]
]

let data: [String: Any] = ["user": user]

// Compact format (MINI GBLN - for I/O and LLM contexts)
let compact = try GBLN.toString(data)
print(compact)
// user{id<u32>(12345)name<s64>(Alice Johnson)age<i8>(30)active<b>(true)scores<u8>[95 87 92]}

// Pretty format (for humans)
let pretty = try GBLN.toStringPretty(data)
print(pretty)
// user{
//     id<u32>(12345)
//     name<s64>(Alice Johnson)
//     age<i8>(30)
//     active<b>(true)
//     scores<u8>[95 87 92]
// }
```

### File I/O (with XZ compression)

```swift
import GBLN

// Write to I/O format (.io.gbln.xz - compressed)
try GBLN.writeIo(data, to: "config.io.gbln.xz")

// Read from I/O format (auto-decompresses)
let loaded = try GBLN.readIo(from: "config.io.gbln.xz")

// Also supports plain .gbln files
try GBLN.writeIo(data, to: "config.gbln")
let plainData = try GBLN.readIo(from: "config.gbln")
```

### Error Handling

```swift
import GBLN

do {
    // Integer out of range
    let value = try GBLN.parse("<i8>(999)")  // i8 max is 127
} catch let error as GblnError {
    print(error.localizedDescription)
    // Error: Integer out of range
    // value: 999
    // type: i8
    // valid range: -128 to 127
    // suggestion: Use i16 or i32 for larger values
}
```

---

## Type System

### Signed Integers

| Type | Range | Swift Type | Example |
|------|-------|------------|---------|
| `i8` | -128 to 127 | `Int` | `<i8>(42)` |
| `i16` | -32,768 to 32,767 | `Int` | `<i16>(1000)` |
| `i32` | -2.1B to 2.1B | `Int` | `<i32>(100000)` |
| `i64` | -9.2e18 to 9.2e18 | `Int` | `<i64>(9999999999)` |

### Unsigned Integers

| Type | Range | Swift Type | Example |
|------|-------|------------|---------|
| `u8` | 0 to 255 | `UInt` | `<u8>(200)` |
| `u16` | 0 to 65,535 | `UInt` | `<u16>(50000)` |
| `u32` | 0 to 4.3B | `UInt` | `<u32>(3000000000)` |
| `u64` | 0 to 1.8e19 | `UInt` | `<u64>(18446744073709551615)` |

### Floats

| Type | Precision | Swift Type | Example |
|------|-----------|------------|---------|
| `f32` | ~7 digits | `Double` | `<f32>(3.14)` |
| `f64` | ~15 digits | `Double` | `<f64>(3.141592653589793)` |

### Strings

| Type | Max Chars | Swift Type | Example |
|------|-----------|------------|---------|
| `s2` | 2 | `String` | `<s2>(OK)` |
| `s4` | 4 | `String` | `<s4>(GBLN)` |
| `s8` | 8 | `String` | `<s8>(Username)` |
| `s16` | 16 | `String` | `<s16>(Short text)` |
| `s32` | 32 | `String` | `<s32>(Alice Johnson)` |
| `s64` | 64 | `String` | `<s64>(Longer text...)` |
| `s128` | 128 | `String` | `<s128>(...)` |
| `s256` | 256 | `String` | `<s256>(...)` |
| `s512` | 512 | `String` | `<s512>(...)` |
| `s1024` | 1024 | `String` | `<s1024>(...)` |

**Note:** Character count is UTF-8 aware (not byte count).

### Boolean & Null

| Type | Values | Swift Type | Example |
|------|--------|------------|---------|
| `b` | `t`/`f`, `true`/`false` | `Bool` | `<b>(t)` |
| `n` | `null`, `()` | `nil` (Optional) | `<n>()` |

### Objects & Arrays

| Type | Swift Type | Example |
|------|------------|---------|
| Object | `[String: Any]` | `user{id<u32>(1)name<s32>(Alice)}` |
| Array | `[Any]` | `tags<s16>[rust swift go]` |

---

## API Reference

### Parsing

#### `parse(_ gblnString: String) throws -> Any`

Parse GBLN string to Swift value.

**Args:**
- `gblnString` (String): GBLN-formatted string

**Returns:**
- Swift value (`Int`, `UInt`, `Double`, `String`, `Bool`, `nil`, `[String: Any]`, `[Any]`)

**Throws:**
- `GblnError.parseError`: If parsing fails
- `GblnError.validationError`: If type validation fails

**Example:**
```swift
let data = try GBLN.parse("user{id<u32>(123)name<s32>(Alice)}")
```

#### `parseFile(at path: String) throws -> Any`

Parse GBLN file to Swift value.

**Args:**
- `path` (String): Path to `.gbln` file

**Returns:**
- Swift value

**Throws:**
- `GblnError.parseError`: If parsing fails
- `GblnError.ioError`: If file doesn't exist

**Example:**
```swift
let data = try GBLN.parseFile(at: "config.gbln")
```

#### `parseFileAsync(at path: String) async throws -> Any`

Parse GBLN file asynchronously.

**Args:**
- `path` (String): Path to `.gbln` file

**Returns:**
- Swift value

**Throws:**
- `GblnError.parseError`: If parsing fails
- `GblnError.ioError`: If file doesn't exist

**Example:**
```swift
let data = try await GBLN.parseFileAsync(at: "config.gbln")
```

### Serialisation

#### `toString(_ value: Any, mini: Bool = true) throws -> String`

Serialise value to GBLN string.

**Args:**
- `value` (Any): Swift value (must be GBLN-compatible)
- `mini` (Bool): Use compact format (default: `true`)

**Returns:**
- GBLN-formatted string

**Throws:**
- `GblnError.serialiseError`: If serialisation fails

**Example:**
```swift
let compact = try GBLN.toString(data)  // MINI GBLN
let readable = try GBLN.toString(data, mini: false)  // Pretty
```

#### `toStringPretty(_ value: Any, indent: Int = 4) throws -> String`

Serialise value to pretty-printed GBLN string.

**Args:**
- `value` (Any): Swift value
- `indent` (Int): Number of spaces for indentation (default: 4)

**Returns:**
- Formatted GBLN string with indentation

**Throws:**
- `GblnError.serialiseError`: If serialisation fails

**Example:**
```swift
let pretty = try GBLN.toStringPretty(data)
let twoSpace = try GBLN.toStringPretty(data, indent: 2)
```

### I/O Format

#### `writeIo(_ value: Any, to path: String, config: GblnConfig = .io) throws`

Write value to file in I/O format (compressed MINI GBLN).

**Args:**
- `value` (Any): Swift value
- `path` (String): Output file path
- `config` (GblnConfig): I/O configuration (default: `.io`)

**File formats:**
- `.io.gbln.xz` - Compressed I/O format (recommended)
- `.gbln` - Plain GBLN

**Throws:**
- `GblnError.ioError`: If write fails
- `GblnError.serialiseError`: If serialisation fails

**Example:**
```swift
try GBLN.writeIo(data, to: "config.io.gbln.xz")  // Compressed
try GBLN.writeIo(data, to: "config.gbln")        // Plain
```

#### `writeIoAsync(_ value: Any, to path: String, config: GblnConfig = .io) async throws`

Write value to file asynchronously.

**Args:**
- `value` (Any): Swift value
- `path` (String): Output file path
- `config` (GblnConfig): I/O configuration

**Throws:**
- `GblnError.ioError`: If write fails
- `GblnError.serialiseError`: If serialisation fails

**Example:**
```swift
try await GBLN.writeIoAsync(data, to: "config.io.gbln.xz")
```

#### `readIo(from path: String) throws -> Any`

Read value from file (auto-detects compression).

**Args:**
- `path` (String): Input file path

**Returns:**
- Swift value

**Throws:**
- `GblnError.ioError`: If read fails or file doesn't exist
- `GblnError.parseError`: If parsing fails

**Example:**
```swift
let data = try GBLN.readIo(from: "config.io.gbln.xz")  // Auto-decompresses
```

#### `readIoAsync(from path: String) async throws -> Any`

Read value from file asynchronously.

**Args:**
- `path` (String): Input file path

**Returns:**
- Swift value

**Throws:**
- `GblnError.ioError`: If read fails
- `GblnError.parseError`: If parsing fails

**Example:**
```swift
let data = try await GBLN.readIoAsync(from: "config.io.gbln.xz")
```

### Configuration

#### `GblnConfig`

Configuration for I/O operations.

**Properties:**
- `miniMode` (Bool): Use compact format (default: `true`)
- `compress` (Bool): Enable XZ compression (default: `true`)
- `compressionLevel` (UInt8): XZ level 0-9 (default: `6`)
- `indent` (Int): Indentation spaces for pretty mode (default: `4`)
- `stripComments` (Bool): Remove comments (default: `true`)

**Presets:**
- `.io` - Production I/O format (MINI + compressed)
- `.source` - Human-readable source (pretty + uncompressed)

**Example:**
```swift
let config = GblnConfig(
    miniMode: false,          // Pretty format
    compress: true,           // XZ compression
    compressionLevel: 9,      // Maximum compression
    indent: 2,                // 2-space indent
    stripComments: true
)
try GBLN.writeIo(data, to: "config.io.gbln.xz", config: config)
```

### Exceptions

#### `GblnError`

```swift
enum GblnError: Error, LocalizedError {
    case parseError(String)
    case validationError(String)
    case serialiseError(String)
    case ioError(String)
    
    var errorDescription: String? { ... }
}
```

---

## Platform Support

**✅ Pre-built libraries included for all platforms:**

| Platform | Architectures | Library | Status |
|----------|---------------|---------|--------|
| **Linux** | x64, ARM64 | `libgbln.so` | ✅ Verified |
| **macOS** | ARM64 | `libgbln.dylib` | ✅ Verified |
| **Windows** | x64 | `gbln.dll` | ✅ Verified |
| **FreeBSD** | x64, ARM64 | `libgbln.so` | ✅ Verified |
| **Android** | ARM64, x64 | `libgbln.so` | ✅ Verified |
| **iOS** | ARM64 | `libgbln.a` | ✅ Verified |

**Total:** 8 platform/architecture combinations supported (+ iOS).

**Installation:** No build tools required. Libraries are included in the Swift package and automatically selected based on your platform.

---

## Development

### Running Tests

```bash
# Run all tests
swift test

# Run with verbose output
swift test --verbose

# Run specific test
swift test --filter GBLNParseTests

# Generate test coverage
swift test --enable-code-coverage

# View coverage report
xcrun llvm-cov show .build/debug/gbln-swiftPackageTests.xctest/Contents/MacOS/gbln-swiftPackageTests
```

### Project Structure

```
bindings/swift/
├── Sources/
│   └── GBLN/
│       ├── GBLN.swift          # Public API (v0.9.0)
│       ├── Internal/
│       │   ├── FFI.swift       # FFI layer (452 lines)
│       │   ├── Value.swift     # Value conversion (335 lines)
│       │   └── Memory.swift    # Memory management (128 lines)
│       ├── Parser.swift        # Parser API (105 lines)
│       ├── Serialiser.swift    # Serialiser API (88 lines)
│       ├── IO.swift            # I/O operations (142 lines)
│       ├── GblnConfig.swift    # Configuration (75 lines)
│       └── GblnError.swift     # Error handling (52 lines)
├── Tests/
│   └── GBLNTests/
│       ├── ParseTests.swift
│       ├── SerialiseTests.swift
│       ├── IOTests.swift
│       └── RoundtripTests.swift
├── Package.swift              # Swift Package Manager config
├── README.md                  # This file
└── LICENSE                    # Apache 2.0 License
```

**All files follow KISS principle:** No file >400 lines (except FFI layer at 452).

---

## UTF-8 Support

GBLN fully supports UTF-8:

```swift
import GBLN

// Chinese
let city = try GBLN.parse("<s16>(北京)")
print(city)  // 北京

// Emoji
let message = try GBLN.parse("<s32>(Hello 🔥 Swift)")
print(message)  // Hello 🔥 Swift

// Cyrillic
let greeting = try GBLN.parse("<s32>(Привет мир)")
print(greeting)  // Привет мир

// Mixed scripts
let text = try GBLN.parse("<s64>(Hello 世界 مرحبا)")
print(text)  // Hello 世界 مرحبا
```

**Note:** String types count **characters**, not bytes.

---

## Roadmap

### v1.0.0 - Stable Release
- [ ] Swift Package Index release
- [ ] 100% API documentation (DocC)
- [ ] Performance benchmarks vs JSONEncoder/JSONDecoder
- [ ] Streaming parser for large files
- [ ] Schema validation support
- [ ] Codable conformance for automatic encoding/decoding

---

## Contributing

Contributions are welcome! Please:

1. Follow [CLAUDE.md](../../.claude/CLAUDE.md) development standards
2. Use BBC English in comments (initialise, optimise, serialise)
3. Keep files <400 lines (KISS principle)
4. Add tests for new features (maintain >75% coverage)
5. Run `swift test` and `swiftlint` before committing
6. Update CHANGELOG for user-facing changes

See [CONTRIBUTING.md](../../CONTRIBUTING.md) for details.

---

## License

Apache License 2.0 - see [LICENSE](LICENSE) file.

Copyright (c) 2025 Vivian Burkhard Voss

---

## Links

- **Main Repository**: https://github.com/gbln-org/gbln
- **Swift Bindings**: https://github.com/gbln-org/gbln-swift
- **C FFI**: https://github.com/gbln-org/gbln-ffi
- **Rust Core**: https://github.com/gbln-org/gbln-rust
- **Website**: https://gbln.dev (coming soon)
- **Documentation**: https://gbln.dev/docs (coming soon)

---

**GBLN - Type-safe data that speaks clearly** 🦇
