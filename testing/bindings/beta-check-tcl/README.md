# GBLN Tcl BETA Test Templates

**Status**: FS-ENABLED  
**Total Tests**: 45  
**Framework**: tcltest

## Adaptation from Python Template

### Test Structure

```tcl
package require tcltest
namespace import tcltest::*

package require gbln

test parse-integer-i32 {Parse integer i32} -body {
    set result [gbln::parse {<i32>(42)}]
    dict values $result
} -result {42}
```

### Key Differences

- **Framework**: tcltest package
- **Assertions**: `test name {description} -body {...} -result {...}`
- **Error Handling**: `test name ... -body {...} -returnCodes error -match glob -result {*error*}`
- **Types**: Everything is a string in Tcl (convert as needed)
- **Empty**: Use `{}` for null/empty
- **Lists**: Space-separated for arrays
- **Dicts**: Key-value pairs for objects

### File Organization

```
tests/
├── parse.test (24 tests)
├── object_array.test (13 tests)
├── config.test (7 tests)
├── ffi.test (4 tests)
└── io.test (6 tests)
```

### Running Tests

```bash
tclsh tests/all.tcl
tclsh tests/parse.test
```

## Test Template Pattern

```tcl
test parse-string {Parse string} -body {
    set result [gbln::parse {<s32>(Hello World)}]
    dict values $result
} -result {{Hello World}}

test parse-invalid-syntax {Invalid syntax throws error} -body {
    gbln::parse {<i32>(invalid)}
} -returnCodes error -match glob -result {*parse error*}

test general-function {General function test} -body {
    set input {
        user{
            id<u32>(12345)
            name<s64>(Alice Johnson)
        }
    }
    # ... test logic
} -result {...}
```

## TODO for Implementation

1. Copy Python template structure
2. Convert pytest to tcltest format
3. Adapt assertions (assert → test -body -result)
4. Use Tcl's builtin file operations (open, read, close)
5. Run `tclsh tests/all.tcl` with coverage tools
