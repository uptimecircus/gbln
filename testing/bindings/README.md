# GBLN Binding Test Templates - Master Index

This directory contains **unified test templates** for all GBLN language bindings (v0.9.0 BETA certification).

## Template Status

| Language | Status | Tests | Notes |
|----------|--------|-------|-------|
| Python | ✅ Complete | 45 | Reference implementation (FS-enabled) |
| Kotlin | ✅ Complete | 45 | FS-enabled, JUnit 5 |
| JavaScript | ✅ Complete | 41 | **FS-disabled** (WASM), no I/O tests |
| Swift | 📋 Template | 45 | FS-enabled, XCTest |
| Go | 📋 Template | 45 | FS-enabled, testing package |
| Java | 📋 Template | 45 | FS-enabled, JUnit 5 |
| C# | 📋 Template | 45 | FS-enabled, xUnit/NUnit |
| C++ | 📋 Template | 45 | FS-enabled, Google Test |
| Ruby | 📋 Template | 45 | FS-enabled, RSpec/Minitest |
| PHP | 📋 Template | 45 | FS-enabled, PHPUnit |
| Perl | 📋 Template | 45 | FS-enabled, Test::More |
| Tcl | 📋 Template | 45 | FS-enabled, tcltest |

## Directory Structure

```
testing/templates/bindings/
├── README.md (this file)
├── beta-check-python/      # Reference (45 tests)
├── beta-check-kotlin/       # Complete (45 tests)
├── beta-check-javascript/   # Complete (41 tests - FS-disabled)
├── beta-check-swift/        # Template
├── beta-check-go/           # Template
├── beta-check-java/         # Template
├── beta-check-csharp/       # Template
├── beta-check-cpp/          # Template
├── beta-check-ruby/         # Template
├── beta-check-php/          # Template
├── beta-check-perl/         # Template
└── beta-check-tcl/          # Template
```

## Test Categories

All FS-enabled bindings must implement:

1. **Parse Tests** (24 tests)
   - Primitives (11): i8/i16/i32/i64, u8/u16/u32/u64, f32/f64, strings, bool, null
   - Error Handling (6): invalid syntax, empty, unterminated, invalid type, range, length
   - UTF-8 (3): Cyrillic, emoji, Chinese
   - Type Validation (3): null/int/bytes input rejection
   - **General Function Test (1)**: MANDATORY round-trip

2. **Objects & Arrays Tests** (13 tests)
   - Object parsing (3)
   - Array parsing (3)
   - Object creation (2)
   - Array creation (2)
   - Mixed types (1)
   - Pretty printing (1)
   - Round-trip (1)

3. **Config Tests** (7 tests)
   - Defaults, custom values
   - Compression level validation (0-9)
   - Indent validation (≥0)
   - Mini mode effects
   - Indent size effects
   - Immutability

4. **FFI Tests** (4 tests)
   - Library loaded
   - Has gbln_parse
   - Has gbln_to_string
   - Has gbln_value_free

5. **I/O Tests** (6 tests) - **FS-enabled only**
   - Write/read compressed
   - Write/read uncompressed
   - Compression reduces size
   - Round-trip complex
   - File not found
   - Invalid compression level

## FS-Disabled Bindings (JavaScript/WASM)

JavaScript binding has **41 tests** (no I/O):
- ✅ Parse Tests (24)
- ✅ Objects & Arrays Tests (13)
- ❌ Config Tests (WASM doesn't expose)
- ❌ FFI Tests (WASM abstraction)
- ❌ I/O Tests (no filesystem)

## Adaptation Guidelines

### Test Framework Mapping

| Language | Framework | Assertion Style |
|----------|-----------|-----------------|
| Python | pytest | `assert x == y` |
| Kotlin | JUnit 5 | `assertEquals(expected, actual)` |
| JavaScript | Node.js | `assert.strictEqual(actual, expected)` |
| Swift | XCTest | `XCTAssertEqual(actual, expected)` |
| Go | testing | `if actual != expected { t.Errorf(...) }` |
| Java | JUnit 5 | `assertEquals(expected, actual)` |
| C# | xUnit | `Assert.Equal(expected, actual)` |
| C++ | Google Test | `EXPECT_EQ(expected, actual)` |
| Ruby | RSpec | `expect(actual).to eq(expected)` |
| PHP | PHPUnit | `$this->assertEquals($expected, $actual)` |
| Perl | Test::More | `is($actual, $expected, 'message')` |
| Tcl | tcltest | `test ... {expr} {expected}` |

### Type System Mapping

| GBLN | Python | Kotlin | JavaScript | Swift | Go | Java | C# | C++ | Ruby | PHP | Perl | Tcl |
|------|--------|--------|------------|-------|----|----- |----|-----|------|-----|------|-----|
| i8-i64 | int | Long | Number | Int | int64 | long | long | int64_t | Integer | int | int | int |
| u8-u64 | int | Long | Number | UInt | uint64 | long | ulong | uint64_t | Integer | int | int | int |
| f32/f64 | float | Double | Number | Double | float64 | double | double | double | Float | float | float | double |
| string | str | String | string | String | string | String | string | string | String | string | string | string |
| bool | bool | Boolean | boolean | Bool | bool | boolean | bool | bool | TrueClass | bool | int | int |
| null | None | null | null | nil | nil | null | null | nullptr | nil | null | undef | {} |

### Language-Specific Adaptations

**Swift**:
- Use `XCTest` framework
- Separate files for each test class
- `XCTAssertEqual`, `XCTAssertThrows`
- Foundation imports for file I/O

**Go**:
- Use `testing` package
- `_test.go` file suffix
- `t.Errorf()` for failures
- `os` package for I/O

**Java**:
- JUnit 5 (`@Test`, `@TempDir`)
- `assertEquals(expected, actual)`
- `assertThrows(Exception.class, () -> ...)`
- `java.nio.file.Path` for I/O

**C#**:
- xUnit or NUnit
- `Assert.Equal(expected, actual)`
- `Assert.Throws<Exception>(() => ...)`
- `System.IO` for file operations

**C++**:
- Google Test (`TEST(Suite, Name)`)
- `EXPECT_EQ(expected, actual)`
- `EXPECT_THROW(code, exception)`
- `<fstream>` for I/O

**Ruby**:
- RSpec (`describe`, `it`, `expect`)
- Or Minitest (`def test_name`)
- `expect(actual).to eq(expected)`
- `File` class for I/O

**PHP**:
- PHPUnit (`class XTest extends TestCase`)
- `$this->assertEquals($expected, $actual)`
- `$this->expectException(Exception::class)`
- `file_get_contents`/`file_put_contents`

**Perl**:
- Test::More (`use Test::More tests => N`)
- `is($actual, $expected, 'msg')`
- `eval { ... }; like($@, qr/.../, 'msg')`
- Builtin file operations

**Tcl**:
- tcltest package
- `test name {code} {expected}`
- `catch { ... } result`
- `open`/`read`/`close`

## BETA Certification Checklist

For each binding to achieve v0.9.0 BETA:

- [ ] All tests passing (100% success rate)
- [ ] Code coverage ≥70%
- [ ] General Function Test included (MANDATORY)
- [ ] README updated to BETA status
- [ ] Version set to 0.9.0
- [ ] All 8 C FFI libraries included
- [ ] File size discipline (<400 lines per file)
- [ ] BBC English in comments
- [ ] Package distribution configured

## Usage

1. **Copy template** to your binding's test directory
2. **Adapt syntax** to language idioms
3. **Run tests** to verify functionality
4. **Fix implementation** if tests reveal issues
5. **Achieve 100% pass rate** before BETA certification
6. **Measure coverage** (must be ≥70%)

## Cross-Language Test Fixtures

Shared GBLN test files are in `testing/fixtures/`:
- `simple.gbln` - Basic object
- `nested.gbln` - Nested structures
- `arrays.gbln` - Array types
- `unicode.gbln` - UTF-8 strings
- `complex.gbln` - Large structure

Use these for consistent cross-language validation.

## Questions?

See:
- Master certification ticket: `.claude/tickets/900-gbln-qs-binding-beta-check.md`
- Test standard: `.claude/tickets/BINDING_TEST_STANDARD.md`
- Main README: `../../README.md`

---

**GBLN Test Templates v0.9.0 BETA**  
*Unified quality standards for all language bindings*
