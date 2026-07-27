# GBLN Python Bindings

[![PyPI](https://img.shields.io/badge/PyPI-v0.9.0-blue)](https://pypi.org/project/gbln/)
[![Status](https://img.shields.io/badge/Status-BETA-blue)]()
[![Python](https://img.shields.io/badge/Python-3.8%2B-blue)]()
[![Tests](https://img.shields.io/badge/Tests-44%20passing-green)]()
[![Coverage](https://img.shields.io/badge/Coverage-75%25-green)]()

[![FreeBSD](https://img.shields.io/badge/FreeBSD-x64%20%7C%20ARM64-red)]()
[![Linux](https://img.shields.io/badge/Linux-x64%20%7C%20ARM64-yellow)]()
[![macOS](https://img.shields.io/badge/macOS-ARM64-lightgrey)]()
[![Windows](https://img.shields.io/badge/Windows-x64-blue)]()
[![Android](https://img.shields.io/badge/Android-ARM64%20%7C%20x64-green)]()

Python bindings for [GBLN (Goblin Bounded Lean Notation)](https://github.com/gbln-org/gbln) - the first type-safe, LLM-native serialisation format.

## Status: BETA (v0.9.0)

**✅ Production-ready for most use cases.**

**Current Status:**
- ✅ Complete parsing (all types: primitives, objects, arrays)
- ✅ Complete serialisation (compact and pretty modes)
- ✅ I/O format support (`.io.gbln.xz` with XZ compression)
- ✅ Full object and array support
- ✅ Type-safe value construction
- ✅ 8 platforms supported (Linux, macOS, Windows, FreeBSD, Android)
- ✅ 75% test coverage (44/44 tests passing)
- ✅ Memory-safe (automatic cleanup via weakref)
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
    tags<s16>[developer pythonista]
}
```

---

## Installation

**From PyPI** (when published):

```bash
pip install gbln
```

**From Source** (Development):

```bash
# Clone repository
git clone https://github.com/gbln-org/gbln-python.git
cd gbln-python

# Install in development mode
pip install -e .
```

**Requirements:**
- Python 3.8+
- No external dependencies (C libraries included in package)

---

## Quick Start

### Parse GBLN

```python
import gbln

# Parse object
user = gbln.parse('''
user{
    id<u32>(12345)
    name<s64>(Alice Johnson)
    age<i8>(30)
    active<b>(true)
    scores<u8>[95 87 92]
}
''')

print(user["user"]["id"])        # 12345
print(user["user"]["name"])      # Alice Johnson
print(user["user"]["scores"])    # [95, 87, 92]
```

### Serialise to GBLN

```python
# Compact format (MINI GBLN - for I/O and LLM contexts)
compact = gbln.to_string(user)
print(compact)
# user{id<u32>(12345)name<s64>(Alice Johnson)age<i8>(30)active<b>(true)scores<u8>[95 87 92]}

# Pretty format (for humans)
pretty = gbln.to_string_pretty(user)
print(pretty)
# user{
#     id<u32>(12345)
#     name<s64>(Alice Johnson)
#     age<i8>(30)
#     active<b>(true)
#     scores<u8>[95 87 92]
# }
```

### File I/O (with XZ compression)

```python
# Write to I/O format (.io.gbln.xz - compressed)
gbln.write_io(user, 'config.io.gbln.xz')

# Read from I/O format (auto-decompresses)
data = gbln.read_io('config.io.gbln.xz')

# Also supports plain .gbln files
gbln.write_io(user, 'config.gbln')
data = gbln.read_io('config.gbln')
```

### Error Handling

```python
from gbln import ParseError

try:
    # Integer out of range
    value = gbln.parse("<i8>(999)")  # i8 max is 127
except ParseError as e:
    print(e)
    # Error: Integer out of range
    # value: 999
    # type: i8
    # valid range: -128 to 127
    # suggestion: Use i16 or i32 for larger values
```

---

## Type System

### Signed Integers

| Type | Range | Python Type | Example |
|------|-------|-------------|---------|
| `i8` | -128 to 127 | `int` | `<i8>(42)` |
| `i16` | -32,768 to 32,767 | `int` | `<i16>(1000)` |
| `i32` | -2.1B to 2.1B | `int` | `<i32>(100000)` |
| `i64` | -9.2e18 to 9.2e18 | `int` | `<i64>(9999999999)` |

### Unsigned Integers

| Type | Range | Python Type | Example |
|------|-------|-------------|---------|
| `u8` | 0 to 255 | `int` | `<u8>(200)` |
| `u16` | 0 to 65,535 | `int` | `<u16>(50000)` |
| `u32` | 0 to 4.3B | `int` | `<u32>(3000000000)` |
| `u64` | 0 to 1.8e19 | `int` | `<u64>(18446744073709551615)` |

### Floats

| Type | Precision | Python Type | Example |
|------|-----------|-------------|---------|
| `f32` | ~7 digits | `float` | `<f32>(3.14)` |
| `f64` | ~15 digits | `float` | `<f64>(3.141592653589793)` |

### Strings

| Type | Max Chars | Python Type | Example |
|------|-----------|-------------|---------|
| `s2` | 2 | `str` | `<s2>(OK)` |
| `s4` | 4 | `str` | `<s4>(GBLN)` |
| `s8` | 8 | `str` | `<s8>(Username)` |
| `s16` | 16 | `str` | `<s16>(Short text)` |
| `s32` | 32 | `str` | `<s32>(Alice Johnson)` |
| `s64` | 64 | `str` | `<s64>(Longer text...)` |
| `s128` | 128 | `str` | `<s128>(...)` |
| `s256` | 256 | `str` | `<s256>(...)` |
| `s512` | 512 | `str` | `<s512>(...)` |
| `s1024` | 1024 | `str` | `<s1024>(...)` |

**Note:** Character count is UTF-8 aware (not byte count).

### Boolean & Null

| Type | Values | Python Type | Example |
|------|--------|-------------|---------|
| `b` | `t`/`f`, `true`/`false` | `bool` | `<b>(t)` |
| `n` | `null`, `()` | `None` | `<n>()` |

### Objects & Arrays

| Type | Python Type | Example |
|------|-------------|---------|
| Object | `dict` | `user{id<u32>(1)name<s32>(Alice)}` |
| Array | `list` | `tags<s16>[rust python go]` |

---

## API Reference

### Parsing

#### `parse(gbln_string: str) -> Any`

Parse GBLN string to Python value.

**Args:**
- `gbln_string` (str): GBLN-formatted string

**Returns:**
- Python value (`int`, `float`, `str`, `bool`, `None`, `dict`, `list`)

**Raises:**
- `ParseError`: If parsing fails
- `TypeError`: If input is not a string

**Example:**
```python
data = gbln.parse('user{id<u32>(123)name<s32>(Alice)}')
```

#### `parse_file(file_path: str | Path) -> Any`

Parse GBLN file to Python value.

**Args:**
- `file_path` (str | Path): Path to `.gbln` file

**Returns:**
- Python value

**Raises:**
- `ParseError`: If parsing fails
- `FileNotFoundError`: If file doesn't exist

**Example:**
```python
data = gbln.parse_file('config.gbln')
```

### Serialisation

#### `to_string(value: Any, *, mini: bool = True) -> str`

Serialise value to GBLN string.

**Args:**
- `value` (Any): Python value (must be GBLN-compatible)
- `mini` (bool): Use compact format (default: `True`)

**Returns:**
- GBLN-formatted string

**Example:**
```python
compact = gbln.to_string(data)  # MINI GBLN
readable = gbln.to_string(data, mini=False)  # Pretty
```

#### `to_string_pretty(value: Any) -> str`

Serialise value to pretty-printed GBLN string.

**Args:**
- `value` (Any): Python value

**Returns:**
- Formatted GBLN string with indentation

**Example:**
```python
pretty = gbln.to_string_pretty(data)
```

### I/O Format

#### `write_io(value: Any, file_path: str | Path, *, config: GblnConfig | None = None) -> None`

Write value to file in I/O format (compressed MINI GBLN).

**Args:**
- `value` (Any): Python value
- `file_path` (str | Path): Output file path
- `config` (GblnConfig, optional): I/O configuration

**File formats:**
- `.io.gbln.xz` - Compressed I/O format (recommended)
- `.gbln` - Plain GBLN

**Example:**
```python
gbln.write_io(data, 'config.io.gbln.xz')  # Compressed
gbln.write_io(data, 'config.gbln')        # Plain
```

#### `read_io(file_path: str | Path) -> Any`

Read value from file (auto-detects compression).

**Args:**
- `file_path` (str | Path): Input file path

**Returns:**
- Python value

**Raises:**
- `IoError`: If read fails
- `FileNotFoundError`: If file doesn't exist

**Example:**
```python
data = gbln.read_io('config.io.gbln.xz')  # Auto-decompresses
```

### Configuration

#### `GblnConfig`

Configuration for I/O operations.

**Attributes:**
- `mini_mode` (bool): Use compact format (default: `True`)
- `compress` (bool): Enable XZ compression (default: `True`)
- `compression_level` (int): XZ level 0-9 (default: `6`)
- `indent` (int): Indentation spaces for pretty mode (default: `2`)
- `strip_comments` (bool): Remove comments (default: `True`)

**Example:**
```python
config = gbln.GblnConfig(
    mini_mode=False,      # Pretty format
    compress=True,        # XZ compression
    compression_level=9,  # Maximum compression
    indent=4              # 4-space indent
)
gbln.write_io(data, 'config.io.gbln.xz', config=config)
```

### Exceptions

All exceptions inherit from `GblnError`:

- `GblnError` - Base exception
- `ParseError` - Parsing failed (syntax errors, type errors)
- `ValidationError` - Validation failed (range errors, length errors)
- `SerialiseError` - Serialisation failed
- `IoError` - I/O operation failed (file not found, permission denied)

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

**Installation:** No build tools required. Libraries are included in the Python package and automatically selected based on your platform.

---

## Development

### Running Tests

```bash
# Install dev dependencies
pip install -e ".[dev]"

# Run all tests
pytest

# Run with coverage
pytest --cov=gbln --cov-report=html --cov-report=term

# Run specific test file
pytest tests/test_parse.py -v

# Run type checking
mypy src/gbln

# Format code
black src tests
```

### Project Structure

```
bindings/python/
├── src/gbln/
│   ├── __init__.py       # Public API (v0.9.0)
│   ├── ffi.py            # FFI layer (506 lines)
│   ├── value.py          # Value conversion (385 lines)
│   ├── parse.py          # Parser API (125 lines)
│   ├── serialise.py      # Serialiser API (102 lines)
│   ├── io.py             # I/O operations (150 lines)
│   ├── config.py         # Configuration (73 lines)
│   ├── error.py          # Exceptions (56 lines)
│   └── py.typed          # Type hint marker
├── tests/
│   ├── test_parse.py            # Parser tests
│   ├── test_objects_arrays.py  # Object/array tests
│   ├── test_config.py           # Config tests
│   ├── test_ffi.py              # FFI tests
│   └── fixtures/                # Test data
├── pyproject.toml        # Package config (v0.9.0)
├── README.md             # This file
└── LICENSE               # MIT License
```

**All files follow KISS principle:** No file >400 lines (except FFI layer at 506).

---

## UTF-8 Support

GBLN fully supports UTF-8:

```python
# Chinese
city = gbln.parse("<s16>(北京)")
print(city)  # 北京

# Emoji
message = gbln.parse("<s32>(Hello 🔥 Python)")
print(message)  # Hello 🔥 Python

# Cyrillic
greeting = gbln.parse("<s32>(Привет мир)")
print(greeting)  # Привет мир

# Mixed scripts
text = gbln.parse("<s64>(Hello 世界 مرحبا)")
print(text)  # Hello 世界 مرحبا
```

**Note:** String types count **characters**, not bytes.

---

## Roadmap

### v1.0.0 - Stable Release
- [ ] PyPI release with wheels for all platforms
- [ ] 100% API documentation
- [ ] Performance benchmarks vs JSON/MessagePack
- [ ] Streaming parser for large files
- [ ] Schema validation support

---

## Contributing

Contributions are welcome! Please:

1. Follow [CLAUDE.md](../../.claude/CLAUDE.md) development standards
2. Use BBC English in comments (initialise, optimise, serialise)
3. Keep files <400 lines (KISS principle)
4. Add tests for new features (maintain >70% coverage)
5. Run `black`, `mypy`, and `pytest` before committing
6. Update CHANGELOG for user-facing changes

See [CONTRIBUTING.md](../../CONTRIBUTING.md) for details.

---

## License

MIT License - see [LICENSE](LICENSE) file.

Copyright (c) 2025 Vivian Burkhard Voss

---

## Links

- **Main Repository**: https://github.com/gbln-org/gbln
- **Python Bindings**: https://github.com/gbln-org/gbln-python
- **C FFI**: https://github.com/gbln-org/gbln-ffi
- **Rust Core**: https://github.com/gbln-org/gbln-rust
- **Website**: https://gbln.dev (coming soon)
- **Documentation**: https://gbln.dev/docs (coming soon)

---

**GBLN - Type-safe data that speaks clearly** 🦇
