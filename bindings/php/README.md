# GBLN PHP Bindings

[![Packagist](https://img.shields.io/badge/Packagist-v0.9.0-blue)](https://packagist.org/packages/gbln/gbln)
[![Status](https://img.shields.io/badge/Status-BETA-blue)]()
[![PHP](https://img.shields.io/badge/PHP-7.4%2B-blue)]()
[![Tests](https://img.shields.io/badge/Tests-36%20passing-green)]()
[![Coverage](https://img.shields.io/badge/Coverage-74%25-green)]()

[![FreeBSD](https://img.shields.io/badge/FreeBSD-x64%20%7C%20ARM64-red)]()
[![Linux](https://img.shields.io/badge/Linux-x64%20%7C%20ARM64-yellow)]()
[![macOS](https://img.shields.io/badge/macOS-ARM64-lightgrey)]()
[![Windows](https://img.shields.io/badge/Windows-x64-blue)]()
[![Android](https://img.shields.io/badge/Android-ARM64%20%7C%20x64-green)]()

PHP bindings for [GBLN (Goblin Bounded Lean Notation)](https://github.com/gbln-org/gbln) - the first type-safe, LLM-native serialisation format.

## Status: BETA (v0.9.0)

**✅ Production-ready for most use cases.**

**Current Status:**
- ✅ Complete parsing (all types: primitives, objects, arrays)
- ✅ Complete serialisation (compact and pretty modes)
- ✅ I/O format support (`.io.gbln.xz` with XZ compression)
- ✅ Full object and array support
- ✅ Type-safe value construction
- ✅ 8 platforms supported (Linux, macOS, Windows, FreeBSD, Android)
- ✅ 74% test coverage (36/36 tests passing)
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
    tags<s16>[developer php-expert]
}
```

---

## Installation

**Via Composer:**

```bash
composer require gbln/gbln
```

**From Source** (Development):

```bash
# Clone repository
git clone https://github.com/gbln-org/gbln-php.git
cd gbln-php

# Install dependencies
composer install

# Run tests
composer test
```

**Requirements:**
- PHP 7.4+
- FFI extension (enabled by default in PHP 7.4+)
- mbstring extension (for UTF-8 support)
- No external dependencies (C libraries included in package)

---

## Quick Start

### Parse GBLN

```php
<?php
require 'vendor/autoload.php';

use GBLN\GBLN;

// Parse object
$gbln = <<<'GBLN'
user{
    id<u32>(12345)
    name<s64>(Alice Johnson)
    age<i8>(30)
    active<b>(true)
    scores<u8>[95 87 92]
}
GBLN;

$data = GBLN::parse($gbln);

echo $data['user']['id'];        // 12345
echo $data['user']['name'];      // Alice Johnson
print_r($data['user']['scores']); // [95, 87, 92]
```

### Serialise to GBLN

```php
<?php
use GBLN\GBLN;

// Create data structure
$user = [
    'id' => 12345,
    'name' => 'Alice Johnson',
    'age' => 30,
    'active' => true,
    'scores' => [95, 87, 92]
];

$data = ['user' => $user];

// Compact format (MINI GBLN - for I/O and LLM contexts)
$compact = GBLN::toString($data);
echo $compact;
// user{id<u32>(12345)name<s64>(Alice Johnson)age<i8>(30)active<b>(true)scores<u8>[95 87 92]}

// Pretty format (for humans)
$pretty = GBLN::toStringPretty($data);
echo $pretty;
// user{
//     id<u32>(12345)
//     name<s64>(Alice Johnson)
//     age<i8>(30)
//     active<b>(true)
//     scores<u8>[95 87 92]
// }
```

### File I/O (with XZ compression)

```php
<?php
use GBLN\GBLN;

// Write to I/O format (.io.gbln.xz - compressed)
GBLN::writeIo($data, 'config.io.gbln.xz');

// Read from I/O format (auto-decompresses)
$loaded = GBLN::readIo('config.io.gbln.xz');

// Also supports plain .gbln files
GBLN::writeIo($data, 'config.gbln');
$plainData = GBLN::readIo('config.gbln');
```

### Error Handling

```php
<?php
use GBLN\GBLN;
use GBLN\Exception\ParseException;

try {
    // Integer out of range
    $value = GBLN::parse("<i8>(999)");  // i8 max is 127
} catch (ParseException $e) {
    echo $e->getMessage();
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

| Type | Range | PHP Type | Example |
|------|-------|----------|---------|
| `i8` | -128 to 127 | `int` | `<i8>(42)` |
| `i16` | -32,768 to 32,767 | `int` | `<i16>(1000)` |
| `i32` | -2.1B to 2.1B | `int` | `<i32>(100000)` |
| `i64` | -9.2e18 to 9.2e18 | `int` | `<i64>(9999999999)` |

### Unsigned Integers

| Type | Range | PHP Type | Example |
|------|-------|----------|---------|
| `u8` | 0 to 255 | `int` | `<u8>(200)` |
| `u16` | 0 to 65,535 | `int` | `<u16>(50000)` |
| `u32` | 0 to 4.3B | `int` | `<u32>(3000000000)` |
| `u64` | 0 to 1.8e19 | `int` | `<u64>(18446744073709551615)` |

### Floats

| Type | Precision | PHP Type | Example |
|------|-----------|----------|---------|
| `f32` | ~7 digits | `float` | `<f32>(3.14)` |
| `f64` | ~15 digits | `float` | `<f64>(3.141592653589793)` |

### Strings

| Type | Max Chars | PHP Type | Example |
|------|-----------|----------|---------|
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

| Type | Values | PHP Type | Example |
|------|--------|----------|---------|
| `b` | `t`/`f`, `true`/`false` | `bool` | `<b>(t)` |
| `n` | `null`, `()` | `null` | `<n>()` |

### Objects & Arrays

| Type | PHP Type | Example |
|------|----------|---------|
| Object | `array` (assoc) | `user{id<u32>(1)name<s32>(Alice)}` |
| Array | `array` (indexed) | `tags<s16>[rust php go]` |

---

## API Reference

### Parsing

#### `parse(string $gblnString): mixed`

Parse GBLN string to PHP value.

**Args:**
- `$gblnString` (string): GBLN-formatted string

**Returns:**
- PHP value (`int`, `float`, `string`, `bool`, `null`, `array`)

**Throws:**
- `ParseException`: If parsing fails
- `ValidationException`: If type validation fails

**Example:**
```php
$data = GBLN::parse('user{id<u32>(123)name<s32>(Alice)}');
```

#### `parseFile(string $path): mixed`

Parse GBLN file to PHP value.

**Args:**
- `$path` (string): Path to `.gbln` file

**Returns:**
- PHP value

**Throws:**
- `ParseException`: If parsing fails
- `IOException`: If file doesn't exist

**Example:**
```php
$data = GBLN::parseFile('config.gbln');
```

### Serialisation

#### `toString(mixed $value, array $options = []): string`

Serialise value to GBLN string (compact mode).

**Args:**
- `$value` (mixed): PHP value (must be GBLN-compatible)
- `$options` (array): Optional configuration (e.g., `['mini' => false]`)

**Returns:**
- GBLN-formatted string (MINI mode by default)

**Throws:**
- `SerialiseException`: If serialisation fails

**Example:**
```php
$compact = GBLN::toString($data);  // MINI GBLN
$readable = GBLN::toString($data, ['mini' => false]);  // Pretty
```

#### `toStringPretty(mixed $value, int $indent = 4): string`

Serialise value to pretty-printed GBLN string.

**Args:**
- `$value` (mixed): PHP value
- `$indent` (int): Number of spaces for indentation (default: 4)

**Returns:**
- Formatted GBLN string with indentation

**Throws:**
- `SerialiseException`: If serialisation fails

**Example:**
```php
$pretty = GBLN::toStringPretty($data);
$twoSpace = GBLN::toStringPretty($data, 2);
```

### I/O Format

#### `writeIo(mixed $value, string $path, ?GblnConfig $config = null): void`

Write value to file in I/O format (compressed MINI GBLN).

**Args:**
- `$value` (mixed): PHP value
- `$path` (string): Output file path
- `$config` (?GblnConfig): Optional I/O configuration

**File formats:**
- `.io.gbln.xz` - Compressed I/O format (recommended)
- `.gbln` - Plain GBLN

**Throws:**
- `IOException`: If write fails
- `SerialiseException`: If serialisation fails

**Example:**
```php
GBLN::writeIo($data, 'config.io.gbln.xz');  // Compressed
GBLN::writeIo($data, 'config.gbln');        // Plain
```

#### `readIo(string $path): mixed`

Read value from file (auto-detects compression).

**Args:**
- `$path` (string): Input file path

**Returns:**
- PHP value

**Throws:**
- `IOException`: If read fails or file doesn't exist
- `ParseException`: If parsing fails

**Example:**
```php
$data = GBLN::readIo('config.io.gbln.xz');  // Auto-decompresses
```

### Configuration

#### `GblnConfig`

Configuration for I/O operations.

**Properties:**
- `$miniMode` (bool): Use compact format (default: `true`)
- `$compress` (bool): Enable XZ compression (default: `true`)
- `$compressionLevel` (int): XZ level 0-9 (default: `6`)
- `$indent` (int): Indentation spaces for pretty mode (default: `4`)
- `$stripComments` (bool): Remove comments (default: `true`)

**Example:**
```php
use GBLN\GblnConfig;

$config = new GblnConfig(
    miniMode: false,          // Pretty format
    compress: true,           // XZ compression
    compressionLevel: 9,      // Maximum compression
    indent: 2,                // 2-space indent
    stripComments: true
);
GBLN::writeIo($data, 'config.io.gbln.xz', $config);
```

### Exceptions

All exceptions inherit from `GblnException`:

- `GblnException` - Base exception
- `ParseException` - Parsing failed (syntax errors, type errors)
- `ValidationException` - Validation failed (range errors, length errors)
- `SerialiseException` - Serialisation failed
- `IOException` - I/O operation failed (file not found, permission denied)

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

**Installation:** No build tools required. Libraries are included in the Composer package and automatically selected based on your platform.

---

## Development

### Running Tests

```bash
# Run all tests
composer test

# Run with coverage
composer test-coverage

# Run specific test file
./vendor/bin/phpunit tests/ParseTest.php

# Run PHPUnit directly
./vendor/bin/phpunit --testdox

# Static analysis
composer phpstan
```

### Project Structure

```
bindings/php/
├── src/
│   ├── GBLN.php              # Public API (v0.9.0)
│   ├── Internal/
│   │   ├── FFI.php           # FFI layer (438 lines)
│   │   ├── Value.php         # Value conversion (325 lines)
│   │   └── Memory.php        # Memory management (115 lines)
│   ├── Parser.php            # Parser API (102 lines)
│   ├── Serialiser.php        # Serialiser API (92 lines)
│   ├── IO.php                # I/O operations (128 lines)
│   ├── GblnConfig.php        # Configuration (72 lines)
│   └── Exception/
│       ├── GblnException.php
│       ├── ParseException.php
│       ├── ValidationException.php
│       ├── SerialiseException.php
│       └── IOException.php
├── tests/
│   ├── ParseTest.php
│   ├── SerialiseTest.php
│   ├── IOTest.php
│   └── RoundtripTest.php
├── composer.json             # Composer config
├── phpunit.xml               # PHPUnit config
├── README.md                 # This file
└── LICENSE                   # Apache 2.0 License
```

**All files follow KISS principle:** No file >400 lines (except FFI layer at 438).

---

## UTF-8 Support

GBLN fully supports UTF-8:

```php
<?php
use GBLN\GBLN;

// Chinese
$city = GBLN::parse("<s16>(北京)");
echo $city;  // 北京

// Emoji
$message = GBLN::parse("<s32>(Hello 🔥 PHP)");
echo $message;  // Hello 🔥 PHP

// Cyrillic
$greeting = GBLN::parse("<s32>(Привет мир)");
echo $greeting;  // Привет мир

// Mixed scripts
$text = GBLN::parse("<s64>(Hello 世界 مرحبا)");
echo $text;  // Hello 世界 مرحبا
```

**Note:** String types count **characters**, not bytes.

---

## Roadmap

### v1.0.0 - Stable Release
- [ ] Packagist release with pre-built libraries
- [ ] 100% API documentation (PHPDoc)
- [ ] Performance benchmarks vs json_encode/json_decode
- [ ] Streaming parser for large files
- [ ] Schema validation support

---

## Contributing

Contributions are welcome! Please:

1. Follow [CLAUDE.md](../../.claude/CLAUDE.md) development standards
2. Use BBC English in comments (initialise, optimise, serialise)
3. Keep files <400 lines (KISS principle)
4. Add tests for new features (maintain >70% coverage)
5. Run `composer test` and `composer phpstan` before committing
6. Update CHANGELOG for user-facing changes

See [CONTRIBUTING.md](../../CONTRIBUTING.md) for details.

---

## License

Apache License 2.0 - see [LICENSE](LICENSE) file.

Copyright (c) 2025 Vivian Burkhard Voss

---

## Links

- **Main Repository**: https://github.com/gbln-org/gbln
- **PHP Bindings**: https://github.com/gbln-org/gbln-php
- **C FFI**: https://github.com/gbln-org/gbln-ffi
- **Rust Core**: https://github.com/gbln-org/gbln-rust
- **Website**: https://gbln.dev (coming soon)
- **Documentation**: https://gbln.dev/docs (coming soon)

---

**GBLN - Type-safe data that speaks clearly** 🦇
