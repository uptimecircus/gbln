# GBLN Swift BETA Test Templates

**Status**: FS-ENABLED  
**Total Tests**: 45  
**Framework**: XCTest

## Adaptation from Python Template

### Test Structure

```swift
import XCTest
@testable import GBLN

class ParseTests: XCTestCase {
    func testParseIntegerI32() {
        let result = try! parse("<i32>(42)")
        // Extract value from result
        XCTAssertEqual(value as! Int, 42)
    }
}
```

### Key Differences

- **Framework**: XCTest instead of pytest
- **Assertions**: `XCTAssertEqual`, `XCTAssertThrows`
- **Error Handling**: `try`/`catch` with `XCTAssertThrowsError`
- **Types**: All integers map to `Int`, floats to `Double`
- **Optionals**: Use `nil` for null values
- **Arrays**: `[Any]` for mixed arrays
- **Dictionaries**: `[String: Any]` for objects

### File Organization

```
Tests/GBLNTests/
├── ParseTests.swift (24 tests)
├── ObjectArrayTests.swift (13 tests)
├── ConfigTests.swift (7 tests)
├── FFITests.swift (4 tests)
└── IOTests.swift (6 tests)
```

### Running Tests

```bash
swift test
```

## Test Template Pattern

```swift
func testParseString() {
    // Given
    let input = "<s32>(Hello World)"
    
    // When
    let result = try! parse(input)
    
    // Then
    XCTAssertEqual(result as! String, "Hello World")
}

func testParseInvalidSyntax() {
    XCTAssertThrowsError(try parse("<i32>(invalid)")) { error in
        XCTAssertTrue(error is ParseError)
    }
}
```

## TODO for Implementation

1. Copy Python template structure
2. Convert pytest tests to XCTest format
3. Adapt assertions (assert → XCTAssert*)
4. Handle Swift type system (Int, Double, String, Bool, nil)
5. Use Foundation for I/O tests (FileManager, URL)
6. Run `swift test` and achieve 100% pass rate
