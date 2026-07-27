# GBLN Ruby BETA Test Templates

**Status**: FS-ENABLED  
**Total Tests**: 45  
**Framework**: RSpec or Minitest

## Adaptation from Python Template

### Test Structure (RSpec)

```ruby
require 'spec_helper'
require 'gbln'

RSpec.describe GBLN do
  describe '.parse' do
    it 'parses integer i32' do
      result = GBLN.parse('<i32>(42)')
      value = result.values.first
      expect(value).to eq(42)
    end
  end
end
```

### Test Structure (Minitest)

```ruby
require 'minitest/autorun'
require 'gbln'

class TestParse < Minitest::Test
  def test_parse_integer_i32
    result = GBLN.parse('<i32>(42)')
    value = result.values.first
    assert_equal 42, value
  end
end
```

### Key Differences

- **Framework**: RSpec (`describe`, `it`, `expect`) or Minitest (`def test_*`)
- **Assertions**: `expect(x).to eq(y)` or `assert_equal y, x`
- **Error Handling**: `expect { ... }.to raise_error(ParseError)`
- **Types**: Ruby integers, floats, strings, true/false, nil
- **Symbols**: May use symbols for hash keys (`:id` vs `"id"`)

### File Organization

```
spec/ (RSpec) or test/ (Minitest)
├── parse_spec.rb (24 tests)
├── object_array_spec.rb (13 tests)
├── config_spec.rb (7 tests)
├── ffi_spec.rb (4 tests)
└── io_spec.rb (6 tests)
```

### Running Tests

```bash
rspec  # RSpec
ruby -Itest test/test_*.rb  # Minitest
```

## Test Template Pattern

```ruby
it 'parses string' do
  result = GBLN.parse('<s32>(Hello World)')
  value = result.values.first
  expect(value).to eq('Hello World')
end

it 'raises error for invalid syntax' do
  expect { GBLN.parse('<i32>(invalid)') }.to raise_error(GBLN::ParseError)
end

it 'performs general function test' do
  input = <<~GBLN
    user{
      id<u32>(12345)
      name<s64>(Alice Johnson)
    }
  GBLN
  # ... test logic
end
```

## TODO for Implementation

1. Copy Python template structure
2. Convert pytest to RSpec/Minitest format
3. Adapt assertions (assert → expect or assert_equal)
4. Use Ruby's File class for I/O tests
5. Run `rspec` or `rake test` with SimpleCov for coverage
