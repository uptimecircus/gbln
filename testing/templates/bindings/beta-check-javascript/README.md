# GBLN JavaScript/TypeScript BETA Test Templates

**Status**: FS-DISABLED (WASM-based, no filesystem access)  
**Total Tests**: 41 (excludes I/O tests)

## Key Differences from Python Template

1. **No I/O Tests**: JavaScript binding uses WASM and cannot access filesystem
2. **No Config Tests**: WASM interface doesn't expose GblnConfig
3. **No FFI Tests**: WASM abstraction hides native library loading
4. **Test Count**: 41 tests vs 45 for FS-enabled bindings

## Test Files

- `parse.test.js` - 24 tests (primitives, errors, UTF-8, type validation, general function)
- `objects_arrays.test.js` - 13 tests (objects, arrays, round-trips, Unicode)
- ~~`config.test.js`~~ - N/A (WASM doesn't expose config)
- ~~`ffi.test.js`~~ - N/A (WASM abstraction)
- ~~`io.test.js`~~ - N/A (no filesystem access)

## Running Tests

```bash
npm test
```

Or with Node.js directly:

```bash
node parse.test.js
node objects_arrays.test.js
```

## BETA Certification Requirements

✅ **24 Parse Tests**
✅ **13 Objects/Arrays Tests**
✅ **1 General Function Test** (MANDATORY)
✅ **100% Test Success Rate**
❌ Code Coverage: Use `c8` or `nyc` for coverage (target: ≥70%)

## Notes

- JavaScript binding is **production-ready** without I/O
- For server-side file operations, use Node.js fs module separately
- WASM provides excellent performance and portability
- Browser-compatible (web target)
