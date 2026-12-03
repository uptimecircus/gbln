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
