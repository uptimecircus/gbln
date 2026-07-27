# Next Steps for Completing GBLN Test Templates

## Current Status

**Completed**: 7/12 bindings (58%)
- ✅ Python (reference) - 5 files
- ✅ Kotlin - 5 files
- ✅ JavaScript - 3 files (FS-disabled)
- ✅ Swift - 5 files
- ✅ Go - 5 files
- ✅ Java - 5 files
- ✅ C# - 5 files
- ✅ C++ - 5 files
- ✅ Ruby - 5 files

**In Progress**: PHP (1/5 files)
- ✅ ParseTest.php
- ⏳ ObjectArrayTest.php
- ⏳ ConfigTest.php
- ⏳ FfiTest.php
- ⏳ IoTest.php

**Pending**: Perl, Tcl

## To Complete PHP (4 files remaining)

Based on actual PHP binding at `bindings/php/`:

### ObjectArrayTest.php
```php
<?php
namespace GBLN\Tests;
use PHPUnit\Framework\TestCase;
// Follow pattern from ParseTest.php
// 13 tests: nested objects, arrays, creation, round-trip
```

### ConfigTest.php
```php
<?php
namespace GBLN\Tests;
use GBLN\Config;
// 7 tests: initialization, options, validation
```

### FfiTest.php
```php
<?php
namespace GBLN\Tests;
use GBLN\FfiWrapper;
// 4 tests: library loading, FFI calls, error handling
```

### IoTest.php
```php
<?php
namespace GBLN\Tests;
use GBLN\Io;
// 6 tests: file operations, XZ compression, errors
```

## To Complete Perl (5 files)

Read: `bindings/perl/t/*.t`

Perl uses:
- Test::More framework
- `is()`, `ok()`, `like()` assertions
- Hash references for objects: `{}`
- Array references: `[]`

Create:
- `t/parse.t`
- `t/object_array.t`
- `t/config.t`
- `t/ffi.t`
- `t/io.t`

## To Complete Tcl (5 files)

Read: `bindings/tcl/tests/*.test`

Tcl uses:
- tcltest package
- `test` command with `-body` and `-result`
- Dict for objects: `dict create`
- List for arrays: `list`

Create:
- `tests/parse.test`
- `tests/object_array.test`
- `tests/config.test`
- `tests/ffi.test`
- `tests/io.test`

## Systematic Approach

For each remaining binding:

1. **Read actual binding code**
   ```bash
   # PHP
   cat bindings/php/tests/ParserTest.php
   cat bindings/php/src/Config.php
   
   # Perl
   cat bindings/perl/t/01-parse.t
   cat bindings/perl/lib/GBLN/Config.pm
   
   # Tcl
   cat bindings/tcl/tests/parse.test
   cat bindings/tcl/lib/gbln/config.tcl
   ```

2. **Extract patterns**
   - Test framework syntax
   - Type conversions
   - API function names
   - Error handling

3. **Create templates**
   - Copy similar language template as base
   - Adapt to actual API from step 1
   - Ensure MANDATORY General Function Test included

4. **Verify completeness**
   - All 5 categories covered
   - Correct assertion syntax
   - Language-appropriate idioms

## Quality Checklist

For each template file:

- [ ] Based on actual binding code (not invented)
- [ ] Uses correct test framework for language
- [ ] Includes all required test categories
- [ ] MANDATORY General Function Test present
- [ ] Language-specific type conversions correct
- [ ] API calls match actual binding
- [ ] Comments explain test purpose
- [ ] Copyright header present

## Final Deliverable

When complete (12/12 bindings):

```
testing/templates/bindings/
├── README.md
├── COMPLETION_STATUS.md
├── NEXT_STEPS.md
├── beta-check-python/ (5 files)
├── beta-check-kotlin/ (5 files)
├── beta-check-javascript/ (3 files)
├── beta-check-swift/ (5 files)
├── beta-check-go/ (5 files)
├── beta-check-java/ (5 files)
├── beta-check-csharp/ (5 files)
├── beta-check-cpp/ (5 files)
├── beta-check-ruby/ (5 files)
├── beta-check-php/ (5 files)
├── beta-check-perl/ (5 files)
└── beta-check-tcl/ (5 files)
```

**Total**: 60 test files (57 at 5 files each + 3 for JS)

## Estimated Effort

- **PHP remaining**: 30 minutes (4 files, patterns established)
- **Perl complete**: 45 minutes (5 files, new framework)
- **Tcl complete**: 45 minutes (5 files, new framework)

**Total remaining**: ~2 hours

## Commands to Run

```bash
# Verify all directories created
ls -la testing/templates/bindings/

# Count completed files
find testing/templates/bindings -name "*.php" -o -name "*.py" -o -name "*.kt" | wc -l

# Commit work
git add testing/templates/
git commit -m "Add BETA v0.9.0 test templates for 7 bindings (35 files)"
```

---

**Priority**: Complete PHP (quick win), then Perl and Tcl for 100% coverage
