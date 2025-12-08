# GBLN PHP BETA Test Templates

**Status**: FS-ENABLED  
**Total Tests**: 45  
**Framework**: PHPUnit

## Adaptation from Python Template

### Test Structure

```php
<?php
use PHPUnit\Framework\TestCase;
use GBLN\Parser;

class ParseTest extends TestCase
{
    public function testParseIntegerI32(): void
    {
        $result = Parser::parse('<i32>(42)');
        $value = array_values($result)[0];
        $this->assertEquals(42, $value);
    }
}
```

### Key Differences

- **Framework**: PHPUnit (`extends TestCase`)
- **Assertions**: `$this->assertEquals($expected, $actual)`
- **Error Handling**: `$this->expectException(ParseException::class)`
- **Types**: PHP integers, floats, strings, true/false, null
- **Arrays**: Associative arrays for objects, indexed for arrays
- **Namespaces**: Use `namespace` and `use` statements

### File Organization

```
tests/
├── ParseTest.php (24 tests)
├── ObjectArrayTest.php (13 tests)
├── ConfigTest.php (7 tests)
├── FfiTest.php (4 tests)
└── IoTest.php (6 tests)
```

### Running Tests

```bash
vendor/bin/phpunit
composer test
```

## Test Template Pattern

```php
public function testParseString(): void
{
    $result = Parser::parse('<s32>(Hello World)');
    $value = array_values($result)[0];
    $this->assertEquals('Hello World', $value);
}

public function testParseInvalidSyntax(): void
{
    $this->expectException(ParseException::class);
    Parser::parse('<i32>(invalid)');
}

public function testGeneralFunction(): void
{
    $input = <<<GBLN
    user{
        id<u32>(12345)
        name<s64>(Alice Johnson)
    }
    GBLN;
    // ... test logic
}
```

## TODO for Implementation

1. Copy Python template structure
2. Convert pytest to PHPUnit format
3. Adapt assertions (assert → $this->assert*)
4. Use PHP's file functions for I/O tests
5. Run `phpunit --coverage-html coverage/` for coverage
