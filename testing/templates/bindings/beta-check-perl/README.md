# GBLN Perl BETA Test Templates

**Status**: FS-ENABLED  
**Total Tests**: 45  
**Framework**: Test::More

## Adaptation from Python Template

### Test Structure

```perl
use strict;
use warnings;
use Test::More tests => 24;
use GBLN qw(parse);

# Parse integer i32
{
    my $result = parse('<i32>(42)');
    my $value = (values %$result)[0];
    is($value, 42, 'Parse integer i32');
}
```

### Key Differences

- **Framework**: Test::More (`use Test::More tests => N`)
- **Assertions**: `is($actual, $expected, 'message')`
- **Error Handling**: `eval { ... }; like($@, qr/error/, 'message')`
- **Types**: Perl scalars (no strict typing)
- **Undef**: Use `undef` for null values
- **References**: Hash refs for objects, array refs for arrays

### File Organization

```
t/
├── 01-parse.t (24 tests)
├── 02-object-array.t (13 tests)
├── 03-config.t (7 tests)
├── 04-ffi.t (4 tests)
└── 05-io.t (6 tests)
```

### Running Tests

```bash
prove -l t/
perl -Ilib t/01-parse.t
```

## Test Template Pattern

```perl
# Parse string
{
    my $result = parse('<s32>(Hello World)');
    my $value = (values %$result)[0];
    is($value, 'Hello World', 'Parse string');
}

# Parse invalid syntax
{
    eval { parse('<i32>(invalid)') };
    like($@, qr/parse error/i, 'Invalid syntax throws error');
}

# General function test
{
    my $input = <<'GBLN';
    user{
        id<u32>(12345)
        name<s64>(Alice Johnson)
    }
GBLN
    # ... test logic
}
```

## TODO for Implementation

1. Copy Python template structure
2. Convert pytest to Test::More format
3. Adapt assertions (assert → is/ok/like)
4. Use Perl's builtin file operations
5. Run `prove -l t/` with Devel::Cover for coverage
