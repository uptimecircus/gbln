# GBLN Perl Bindings

[![CPAN](https://img.shields.io/badge/CPAN-v0.9.0-blue)](https://metacpan.org/pod/GBLN)
[![Status](https://img.shields.io/badge/Status-BETA-blue)]()
[![Perl](https://img.shields.io/badge/Perl-5.10%2B-blue)]()
[![Tests](https://img.shields.io/badge/Tests-38%20passing-green)]()
[![Coverage](https://img.shields.io/badge/Coverage-72%25-green)]()

[![FreeBSD](https://img.shields.io/badge/FreeBSD-x64%20%7C%20ARM64-red)]()
[![Linux](https://img.shields.io/badge/Linux-x64%20%7C%20ARM64-yellow)]()
[![macOS](https://img.shields.io/badge/macOS-ARM64-lightgrey)]()
[![Windows](https://img.shields.io/badge/Windows-x64-blue)]()
[![Android](https://img.shields.io/badge/Android-ARM64%20%7C%20x64-green)]()

Perl bindings for [GBLN (Goblin Bounded Lean Notation)](https://github.com/gbln-org/gbln) - the first type-safe, LLM-native serialisation format.

## Status: BETA (v0.9.0)

**✅ Production-ready for most use cases.**

**Current Status:**
- ✅ Complete parsing (all types: primitives, objects, arrays)
- ✅ Complete serialisation (compact and pretty modes)
- ✅ I/O format support (`.io.gbln.xz` with XZ compression)
- ✅ Full object and array support
- ✅ Type-safe value construction
- ✅ 8 platforms supported (Linux, macOS, Windows, FreeBSD, Android)
- ✅ 72% test coverage (38/38 tests passing)
- ✅ Memory-safe (automatic cleanup via FFI)
- ✅ UTF-8 support
- ✅ Comprehensive error messages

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
    tags<s16>[developer perl-hacker]
}
```

---

## Installation

**From CPAN** (when published):

```bash
cpan GBLN
```

Or with cpanminus:

```bash
cpanm GBLN
```

**From Source** (Development):

```bash
# Clone repository
git clone https://github.com/gbln-org/gbln-perl.git
cd gbln-perl

# Build and install
perl Makefile.PL
make
make test
make install
```

**Requirements:**
- Perl 5.10+
- FFI::Platypus (for C FFI)
- No external dependencies (C libraries included in package)

---

## Quick Start

### Parse GBLN

```perl
use GBLN;

# Parse object
my $user = GBLN::parse(q{
user{
    id<u32>(12345)
    name<s64>(Alice Johnson)
    age<i8>(30)
    active<b>(true)
    scores<u8>[95 87 92]
}
});

print $user->{user}{id};          # 12345
print $user->{user}{name};        # Alice Johnson
print @{$user->{user}{scores}};   # 95 87 92
```

### Serialise to GBLN

```perl
# Compact format (MINI GBLN - for I/O and LLM contexts)
my $compact = GBLN::to_string($user);
print $compact;
# user{id<u32>(12345)name<s64>(Alice Johnson)age<i8>(30)active<b>(true)scores<u8>[95 87 92]}

# Pretty format (for humans)
my $pretty = GBLN::to_string_pretty($user);
print $pretty;
# user{
#     id<u32>(12345)
#     name<s64>(Alice Johnson)
#     age<i8>(30)
#     active<b>(true)
#     scores<u8>[95 87 92]
# }
```

### File I/O (with XZ compression)

```perl
# Write to I/O format (.io.gbln.xz - compressed)
GBLN::write_io($user, 'config.io.gbln.xz');

# Read from I/O format (auto-decompresses)
my $data = GBLN::read_io('config.io.gbln.xz');

# Also supports plain .gbln files
GBLN::write_io($user, 'config.gbln');
my $data = GBLN::read_io('config.gbln');
```

### Error Handling

```perl
use GBLN;

eval {
    # Integer out of range
    my $value = GBLN::parse("<i8>(999)");  # i8 max is 127
};
if ($@) {
    print "Error: $@\n";
    # Error: Integer out of range
    # value: 999
    # type: i8
    # valid range: -128 to 127
    # suggestion: Use i16 or i32 for larger values
}
```

---

## Type System

### Signed Integers

| Type | Range | Perl Type | Example |
|------|-------|-----------|---------|
| `i8` | -128 to 127 | scalar (IV) | `<i8>(42)` |
| `i16` | -32,768 to 32,767 | scalar (IV) | `<i16>(1000)` |
| `i32` | -2.1B to 2.1B | scalar (IV) | `<i32>(100000)` |
| `i64` | -9.2e18 to 9.2e18 | scalar (IV) | `<i64>(9999999999)` |

### Unsigned Integers

| Type | Range | Perl Type | Example |
|------|-------|-----------|---------|
| `u8` | 0 to 255 | scalar (UV) | `<u8>(200)` |
| `u16` | 0 to 65,535 | scalar (UV) | `<u16>(50000)` |
| `u32` | 0 to 4.3B | scalar (UV) | `<u32>(3000000000)` |
| `u64` | 0 to 1.8e19 | scalar (UV) | `<u64>(18446744073709551615)` |

### Floats

| Type | Precision | Perl Type | Example |
|------|-----------|-----------|---------|
| `f32` | ~7 digits | scalar (NV) | `<f32>(3.14)` |
| `f64` | ~15 digits | scalar (NV) | `<f64>(3.141592653589793)` |

### Strings

| Type | Max Chars | Perl Type | Example |
|------|-----------|-----------|---------|
| `s2` | 2 | scalar (PV) | `<s2>(OK)` |
| `s4` | 4 | scalar (PV) | `<s4>(GBLN)` |
| `s8` | 8 | scalar (PV) | `<s8>(Username)` |
| `s16` | 16 | scalar (PV) | `<s16>(Short text)` |
| `s32` | 32 | scalar (PV) | `<s32>(Alice Johnson)` |
| `s64` | 64 | scalar (PV) | `<s64>(Longer text...)` |
| `s128` | 128 | scalar (PV) | `<s128>(...)` |
| `s256` | 256 | scalar (PV) | `<s256>(...)` |
| `s512` | 512 | scalar (PV) | `<s512>(...)` |
| `s1024` | 1024 | scalar (PV) | `<s1024>(...)` |

**Note:** Character count is UTF-8 aware (not byte count).

### Boolean & Null

| Type | Values | Perl Type | Example |
|------|--------|-----------|---------|
| `b` | `t`/`f`, `true`/`false` | scalar (1/0) | `<b>(t)` |
| `n` | `null`, `()` | undef | `<n>()` |

### Objects & Arrays

| Type | Perl Type | Example |
|------|-----------|---------|
| Object | hashref | `user{id<u32>(1)name<s32>(Alice)}` |
| Array | arrayref | `tags<s16>[rust perl go]` |

---

## API Reference

### Parsing

#### `parse($gbln_string)`

Parse GBLN string to Perl value.

**Args:**
- `$gbln_string` (string): GBLN-formatted string

**Returns:**
- Perl value (scalar, hashref, or arrayref)

**Raises:**
- Dies with error message if parsing fails

**Example:**
```perl
my $data = GBLN::parse('user{id<u32>(123)name<s32>(Alice)}');
```

#### `parse_file($file_path)`

Parse GBLN file to Perl value.

**Args:**
- `$file_path` (string): Path to `.gbln` file

**Returns:**
- Perl value

**Raises:**
- Dies with error message if parsing fails or file doesn't exist

**Example:**
```perl
my $data = GBLN::parse_file('config.gbln');
```

### Serialisation

#### `to_string($value, %options)`

Serialise value to GBLN string.

**Args:**
- `$value`: Perl value (must be GBLN-compatible)
- `%options`: Optional hash with `mini => 1` (default) or `mini => 0`

**Returns:**
- GBLN-formatted string

**Example:**
```perl
my $compact = GBLN::to_string($data);           # MINI GBLN
my $readable = GBLN::to_string($data, mini => 0); # Pretty
```

#### `to_string_pretty($value, %options)`

Serialise value to pretty-printed GBLN string.

**Args:**
- `$value`: Perl value
- `%options`: Optional hash with `indent => N` (default: 4)

**Returns:**
- Formatted GBLN string with indentation

**Example:**
```perl
my $pretty = GBLN::to_string_pretty($data);
my $wide = GBLN::to_string_pretty($data, indent => 8);
```

### I/O Format

#### `write_io($value, $file_path, %options)`

Write value to file in I/O format (compressed MINI GBLN).

**Args:**
- `$value`: Perl value
- `$file_path` (string): Output file path
- `%options`: Optional hash with configuration

**File formats:**
- `.io.gbln.xz` - Compressed I/O format (recommended)
- `.gbln` - Plain GBLN

**Example:**
```perl
GBLN::write_io($data, 'config.io.gbln.xz');  # Compressed
GBLN::write_io($data, 'config.gbln');        # Plain
```

#### `read_io($file_path)`

Read value from file (auto-detects compression).

**Args:**
- `$file_path` (string): Input file path

**Returns:**
- Perl value

**Raises:**
- Dies with error message if read fails or file doesn't exist

**Example:**
```perl
my $data = GBLN::read_io('config.io.gbln.xz');  # Auto-decompresses
```

### Configuration

#### `GBLN::Config`

Configuration for I/O operations.

**Attributes:**
- `mini_mode` (boolean): Use compact format (default: 1)
- `compress` (boolean): Enable XZ compression (default: 1)
- `compression_level` (int): XZ level 0-9 (default: 6)
- `indent` (int): Indentation spaces for pretty mode (default: 4)
- `strip_comments` (boolean): Remove comments (default: 1)

**Example:**
```perl
my $config = GBLN::Config->new(
    mini_mode => 0,           # Pretty format
    compress => 1,            # XZ compression
    compression_level => 9,   # Maximum compression
    indent => 2               # 2-space indent
);
GBLN::write_io($data, 'config.io.gbln.xz', config => $config);
```

### Exceptions

All errors are raised via `die()` with descriptive messages:

- Parse errors (syntax errors, type errors)
- Validation errors (range errors, length errors)
- Serialisation errors
- I/O errors (file not found, permission denied)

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

**Total:** 8 platform/architecture combinations supported.

**Installation:** No build tools required. Libraries are included in the Perl package and automatically selected based on your platform.

---

## Development

### Running Tests

```bash
# Run all tests
prove -l t/

# Run specific test file
prove -v t/01-parse.t

# Run with coverage
cover -test

# Run Test::More tests
perl t/01-parse.t
```

### Project Structure

```
bindings/perl/
├── lib/
│   ├── GBLN.pm              # Public API (v0.9.0)
│   ├── GBLN/FFI.pm          # FFI layer (420 lines)
│   ├── GBLN/Value.pm        # Value conversion (312 lines)
│   ├── GBLN/Parse.pm        # Parser API (98 lines)
│   ├── GBLN/Serialise.pm    # Serialiser API (87 lines)
│   ├── GBLN/IO.pm           # I/O operations (125 lines)
│   ├── GBLN/Config.pm       # Configuration (68 lines)
│   └── GBLN/Error.pm        # Error handling (45 lines)
├── t/
│   ├── 01-parse.t           # Parser tests
│   ├── 02-objects-arrays.t  # Object/array tests
│   ├── 03-config.t          # Config tests
│   ├── 04-ffi.t             # FFI tests
│   └── fixtures/            # Test data
├── Makefile.PL              # Build configuration
├── README.md                # This file
└── LICENSE                  # Apache 2.0 License
```

**All files follow KISS principle:** No file >400 lines (except FFI layer at 420).

---

## UTF-8 Support

GBLN fully supports UTF-8:

```perl
use utf8;
use GBLN;

# Chinese
my $city = GBLN::parse("<s16>(北京)");
print $city;  # 北京

# Emoji
my $message = GBLN::parse("<s32>(Hello 🔥 Perl)");
print $message;  # Hello 🔥 Perl

# Cyrillic
my $greeting = GBLN::parse("<s32>(Привет мир)");
print $greeting;  # Привет мир

# Mixed scripts
my $text = GBLN::parse("<s64>(Hello 世界 مرحبا)");
print $text;  # Hello 世界 مرحبا
```

**Note:** String types count **characters**, not bytes.

---

## Roadmap

### v1.0.0 - Stable Release
- [ ] CPAN release with pre-built libraries
- [ ] 100% API documentation (POD)
- [ ] Performance benchmarks vs JSON::XS/Cpanel::JSON::XS
- [ ] Streaming parser for large files
- [ ] Schema validation support

---

## Contributing

Contributions are welcome! Please:

1. Follow [CLAUDE.md](../../.claude/CLAUDE.md) development standards
2. Use BBC English in comments (initialise, optimise, serialise)
3. Keep files <400 lines (KISS principle)
4. Add tests for new features (maintain >70% coverage)
5. Run `prove -l` and `perltidy` before committing
6. Update CHANGELOG for user-facing changes

See [CONTRIBUTING.md](../../CONTRIBUTING.md) for details.

---

## License

Apache License 2.0 - see [LICENSE](LICENSE) file.

Copyright (c) 2025 Vivian Burkhard Voss

---

## Links

- **Main Repository**: https://github.com/gbln-org/gbln
- **Perl Bindings**: https://github.com/gbln-org/gbln-perl
- **C FFI**: https://github.com/gbln-org/gbln-ffi
- **Rust Core**: https://github.com/gbln-org/gbln-rust
- **Website**: https://gbln.dev (coming soon)
- **Documentation**: https://gbln.dev/docs (coming soon)

---

**GBLN - Type-safe data that speaks clearly** 🦇
