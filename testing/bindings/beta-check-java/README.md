# GBLN Java BETA Test Templates

**Status**: FS-ENABLED  
**Total Tests**: 45  
**Framework**: JUnit 5

## Adaptation from Kotlin Template

### Test Structure

```java
package dev.gbln;

import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.io.TempDir;
import java.nio.file.Path;
import static org.junit.jupiter.api.Assertions.*;

class ParseTest {
    @Test
    void testParseIntegerI32() {
        var result = Gbln.parse("<i32>(42>");
        var value = ((Map<String, Object>) result).values().iterator().next();
        assertEquals(42L, value);
    }
}
```

### Key Differences from Kotlin

- **Language**: Java (no extension functions, explicit types)
- **Casting**: More verbose casting required
- **Var**: Use `var` (Java 10+) or explicit types
- **Collections**: `Map<String, Object>`, `List<Object>`
- **Assertions**: Same as Kotlin (JUnit 5)

### File Organization

```
src/test/java/dev/gbln/
├── ParseTest.java (24 tests)
├── ObjectArrayTest.java (13 tests)
├── ConfigTest.java (7 tests)
├── FfiTest.java (4 tests)
└── IoTest.java (6 tests)
```

### Running Tests

```bash
mvn test
gradle test
```

## Test Template Pattern

```java
@Test
void testParseString() {
    var result = Gbln.parse("<s32>(Hello World)");
    var value = ((Map<String, Object>) result).values().iterator().next();
    assertEquals("Hello World", value);
}

@Test
void testParseInvalidSyntax() {
    assertThrows(ParseException.class, () -> {
        Gbln.parse("<i32>(invalid)");
    });
}

@Test
void testGeneralFunction() {
    String input = """
        user{
            id<u32>(12345)
            name<s64>(Alice Johnson)
        }
        """;
    // ... test logic
}
```

## TODO for Implementation

1. Copy Kotlin template structure
2. Convert Kotlin syntax to Java
3. Add explicit type casts where needed
4. Use Java collections (Map, List)
5. Use java.nio.file for I/O tests
6. Run `mvn test` with JaCoCo for coverage
