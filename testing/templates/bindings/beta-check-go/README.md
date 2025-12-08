# GBLN Go BETA Test Templates

**Status**: FS-ENABLED  
**Total Tests**: 45  
**Framework**: testing package

## Adaptation from Python Template

### Test Structure

```go
package gbln_test

import (
    "testing"
    "github.com/gbln-org/gbln-go"
)

func TestParseIntegerI32(t *testing.T) {
    result, err := gbln.Parse("<i32>(42)")
    if err != nil {
        t.Fatalf("Parse failed: %v", err)
    }
    
    value := result.(map[string]interface{})["value"].(int64)
    if value != 42 {
        t.Errorf("Expected 42, got %d", value)
    }
}
```

### Key Differences

- **Framework**: `testing` package (stdlib)
- **Assertions**: `t.Errorf`, `t.Fatalf` (no assert functions)
- **Error Handling**: Return `error`, check explicitly
- **Types**: `int64` for integers, `float64` for floats, `interface{}` for mixed
- **Nil**: Use `nil` for null values
- **Subtests**: Use `t.Run()` for grouping

### File Organization

```
gbln_test/
├── parse_test.go (24 tests)
├── object_array_test.go (13 tests)
├── config_test.go (7 tests)
├── ffi_test.go (4 tests)
└── io_test.go (6 tests)
```

### Running Tests

```bash
go test ./...
go test -v  # verbose
go test -cover  # with coverage
```

## Test Template Pattern

```go
func TestParseString(t *testing.T) {
    result, err := gbln.Parse("<s32>(Hello World)")
    if err != nil {
        t.Fatalf("Expected no error, got %v", err)
    }
    
    value := result.(map[string]interface{})["value"].(string)
    if value != "Hello World" {
        t.Errorf("Expected 'Hello World', got '%s'", value)
    }
}

func TestParseInvalidSyntax(t *testing.T) {
    _, err := gbln.Parse("<i32>(invalid)")
    if err == nil {
        t.Error("Expected error for invalid syntax")
    }
}

func TestGeneralFunction(t *testing.T) {
    t.Run("round-trip", func(t *testing.T) {
        input := `user{id<u32>(12345)name<s64>(Alice Johnson)}`
        // ... test logic
    })
}
```

## TODO for Implementation

1. Copy Python template structure
2. Convert pytest to Go testing format
3. Replace assert with if/t.Errorf
4. Handle Go type system (int64, float64, interface{})
5. Use os package for I/O tests
6. Run `go test -cover` and achieve ≥70% coverage
