# GBLN 1.0.1 and core 0.10.0 - 2026-12-03

## Summary

The specification goes to **1.0.1**: it clarifies 1.0 on 29 points raised by cogship.d's independent reader and writer, and specifies optional typing, which 1.0 promised but contradicted. The Rust core goes to **0.10.0**, because its API changed. The C FFI and every binding that embeds the core follow to 0.10.0. Details: `docs/01-specification.md` Appendix C; record: ticket #207.

---

## Specification 1.0.1

- Comments: `:|` with or without a space, recognised between tokens only, ending at LF, CR or the end of input; `:|` inside a value or an item is content
- A file is a sequence of named records in one key scope; a fragment (one value without a name) is defined for bindings
- Optional typing: untyped values kept as written, inferred in a fixed order (null, boolean, i64, f64, text); bare words in mixed arrays
- Value content, escapes, typed array items, mixed arrays, integers, floats, strings, booleans and null made exact
- Writers preserve declared hints, bounds, untyped text and key order, and refuse what they cannot express
- Error categories named: Syntax, InvalidEncoding, IntegerOutOfRange, StringTooLong, TypeMismatch, InvalidTypeHint, DuplicateKey, NestingTooDeep
- Conformance cases: `testing/conformance/` (58 cases, language-independent)

## Rust core 0.10.0 (breaking)

| Change | Before | After |
|--------|--------|-------|
| Strings | `Value::Str(String)` | `Value::Str(String, usize)`, the declared bound |
| Untyped values | inferred into typed variants | `Value::Untyped(String)`, `Value::inferred()` |
| Typed arrays | `Value::Array` | `Value::TypedArray(TypeHint, Vec<Value>)` |
| Objects | `HashMap<String, Value>` | `gbln::Fields`, in document order |
| Writer | `to_string(&v) -> String` | `to_string(&v) -> Result<String, Error>` |
| Bytes | none | `parse_bytes(&[u8])` |
| Out of range | `TypeMismatch` | `IntegerOutOfRange` |

## C FFI 0.10.0

- The C ABI is unchanged; error codes 13 `ErrorInvalidEncoding` and 14 `ErrorNestingTooDeep` are appended
- An integer out of range reports code 6 (`ErrorIntOutOfRange`) instead of 8
- `gbln.h` declares `GblnConfig` opaque; C code can include the header unchanged (it named an undeclared `RustConfig` before)
- Release libraries are not stripped: on macOS 27, Apple's strip leaves the dylib unloadable

## Bindings 0.10.0

Python, Java, Kotlin, C#, C++, Ruby, Tcl and JavaScript go to 0.10.0, since they embed core 0.10.0. Go, PHP and Swift carry no version number in their sources (tags); Perl keeps its own numbering (0.1.0). Python's test of the empty string now expects an empty document.

## Libraries and build policy

- The owner allowed a local build route without Docker (2026-12-03): `core/ffi/build-local.sh` builds all eight platforms on one macOS ARM64 machine with zig, cargo-zigbuild, nightly build-std (FreeBSD ARM64) and the Android NDK. `docs/builds/BUILD_SYSTEM.md` 5.0 records the decision; `cross` with Docker (`build-all.sh`) stays valid. Both routes: all eight libraries from one commit, clean tree, verified before commit.
- `core/ffi/libs/` holds all eight 0.10.0 libraries, built from core/ffi c16adab. Each exports the 60 functions of `gbln.h`; the 0.9.0 libraries lacked 16 (configuration and I/O).
- Proved on macOS ARM64: the four C test programs linked against `libs/macos-arm64`, and the Python binding's 45 tests. The Linux, FreeBSD, Windows and Android libraries were checked for architecture and exports only; no machine to run them here.

---

# GBLN 1.0.2 and core 0.10.1 - 2026-12-03

## Specification 1.0.2

Four points from cogship.d's implementation of 1.0.1, each with a conformance case (65 cases now):

- Whitespace and comments between a key, its type hint and the opening bracket; whitespace around the name inside `< >`
- Writers write a backslash that forms an unknown escape as it stands, so `\ ` and `\]` in words are written back as read; unknown escapes MUST be kept
- Any text between `<` and `>` that is no type hint (`<s-1>`, `<s+8>`, `<s 8>`, `<>`) is InvalidTypeHint at the first character after `<`
- The Parsing Algorithm no longer calls the type required for single values

## Core, FFI and bindings 0.10.1

Core 0.10.1 implements 1.0.2; the API is unchanged. The FFI and the bindings that embed it follow to 0.10.1; `core/ffi/libs/` holds all eight 0.10.1 libraries, built from core/ffi fd31d2a. The macOS library is now named `@rpath/libgbln.dylib`; it carried the absolute path of the build machine, which broke every program linked against it elsewhere.

## Binding test suites on macOS ARM64 (against the 0.10.1 libraries from fd31d2a)

| Binding | Result | Notes |
|---------|--------|-------|
| Python | 45 of 45 | |
| Ruby | 43 of 43 | 7 failed before, unrelated to 1.0.1: missing `tmpdir`, ASCII-8BIT strings, stale expectations; out-of-range values now raise ValidationError; codes 13 and 14 known |
| Perl | 20 of 20 | could never run before: platform detection returned from inside `eval`, all 61 FFI calls were made as methods, object keys and UTF-8 were mishandled; new `t/02-round-trip.t` |
| Tcl | 41 of 41 | extension rewritten against `gbln.h`, linked to libgbln (ticket #209); before, it loaded 49 functions under names the FFI never had |
| C# | 138 of 138 | FFI layer rewritten one for one with `gbln.h` (ticket #208); before, it crashed: missing `bool* ok`, shifted type enum, double frees |
| Swift | not run | SwiftPM build error unrelated to the library |
| Go, PHP, Java, Kotlin, C++ | not run | toolchains absent on this machine |

---

# GBLN 1.0.3 and core 0.10.2 - 2026-12-03

## Specification 1.0.3

Four points from cogship.d's implementation of 1.0.2, cases 066 to 068 (68 cases now):

- Inside `< >` only space and tab may stand around the name; a line break there is Syntax
- A backslash before LF, CR or tab is written as `\\` plus `\n`, `\r` or `\t`: a writer escapes LF, CR and tab without exception
- Implementation Requirements refer to Writing Escapes
- `testing/conformance/README.md` names the current version

## Core, FFI and bindings 0.10.2

Core 0.10.2 implements the writing rule; the API is unchanged. `core/ffi/libs/` holds all eight 0.10.2 libraries, built from core/ffi b77ef23. All suites pass again against them on macOS ARM64: the four C programs, Python 45, Ruby 43, Perl 20, C# 138, Tcl 41.

## C# NuGet package

The package ships every platform `core/ffi/libs` carries, under its .NET runtime identifier (osx-arm64, linux-x64, linux-arm64, freebsd-x64, freebsd-arm64, win-x64, android-arm64, android-x64), packed at build time from `core/ffi/libs`; before, it carried no native library at all. Proved by inspecting `GBLN.0.10.2.nupkg` and by a scratch project that restores only this package and round-trips on macOS ARM64, portable and as an osx-arm64 publish. Not published to NuGet. The stale copies in `bindings/csharp/runtimes/` are no longer used.
