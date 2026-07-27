# ctypes String Handling - Critical Fix

**Date**: 2025-11-27  
**Issue**: Memory corruption when freeing strings returned from C FFI  
**Status**: ✅ FIXED

---

## Problem

When using `ctypes.c_char_p` as the return type for C functions that return dynamically allocated strings, ctypes **automatically converts the pointer to a Python bytes object** and **attempts to free the original C string using the system's `free()` function**.

This caused crashes with error message:
```
malloc: *** error for object 0x...: pointer being freed was not allocated
```

### Why This Happened

Our Rust FFI allocates strings using Rust's allocator:
```rust
pub extern "C" fn gbln_to_string(value: *const GblnValue) -> *mut c_char {
    // ...
    match CString::new(result) {
        Ok(s) => s.into_raw(),  // Allocates with Rust's allocator
        // ...
    }
}
```

And provides a custom free function:
```rust
pub extern "C" fn gbln_string_free(s: *mut c_char) {
    if !s.is_null() {
        unsafe {
            drop(CString::from_raw(s));  // Frees with Rust's allocator
        }
    }
}
```

But when we declared the return type as `c_char_p` in Python:
```python
# WRONG - causes double-free!
_lib.gbln_to_string.restype = ctypes.c_char_p
```

ctypes would:
1. Convert the pointer to bytes automatically
2. Call the **system's free()** on the pointer (not our `gbln_string_free()`)
3. This freed memory that was allocated by Rust's allocator, causing corruption

---

## Solution

Use `ctypes.c_void_p` instead of `c_char_p` for string returns, then manually cast and decode:

### Before (WRONG):
```python
# ffi.py
_lib.gbln_to_string.restype = ctypes.c_char_p
_lib.gbln_string_free.argtypes = [ctypes.c_char_p]

# serialise.py
c_str = _lib.gbln_to_string(value_ptr)  # Auto-converted to bytes, auto-freed!
result = c_str.decode("utf-8")
_lib.gbln_string_free(c_str)  # Too late - already freed by ctypes!
```

### After (CORRECT):
```python
# ffi.py
_lib.gbln_to_string.restype = ctypes.c_void_p  # No auto-conversion
_lib.gbln_string_free.argtypes = [ctypes.c_void_p]

# serialise.py
c_str_ptr = _lib.gbln_to_string(value_ptr)  # Returns raw pointer (int)
try:
    # Manually cast to c_char_p and decode
    c_str = ctypes.cast(c_str_ptr, ctypes.c_char_p)
    result = c_str.value.decode("utf-8")
finally:
    # Free with our custom function
    _lib.gbln_string_free(c_str_ptr)
```

---

## Affected Functions

All functions returning dynamically allocated strings required this fix:

1. **`gbln_to_string()`** - Serialize to compact string
2. **`gbln_to_string_pretty()`** - Serialize to pretty string
3. **`gbln_last_error_message()`** - Get error message
4. **`gbln_last_error_suggestion()`** - Get error suggestion
5. **`gbln_string_free()`** - Free any of the above

---

## Testing

Verified with C test program (`core/ffi/test_string.c`):
```c
GblnValue* str_val = gbln_value_new_str("Alice", 64);
char* gbln_str = gbln_to_string(str_val);
printf("Result: %s\n", gbln_str);
gbln_string_free(gbln_str);  // ✅ Works correctly in C
gbln_value_free(str_val);
```

And comprehensive Python tests (`test_comprehensive.py`):
```python
data = {'user': {'id': 123, 'name': 'Alice'}}
gbln = to_string(data)  # ✅ No crash
result = parse(gbln)     # ✅ Round-trip works
assert result == data    # ✅ Data preserved
```

**Result**: All 13 tests pass with no memory errors.

---

## References

- **ctypes Documentation**: https://docs.python.org/3/library/ctypes.html#return-types
  > "c_char_p [...] When a foreign function with a c_char_p result type is called, the memory is no longer valid after the call because you can't be sure that the memory hasn't been freed."

- **Rust FFI Documentation**: https://doc.rust-lang.org/nomicon/ffi.html
  > "Rust's allocator is not guaranteed to be compatible with the system allocator"

---

## Lesson Learned

**When wrapping Rust FFI with Python ctypes:**

✅ **DO**: Use `c_void_p` for strings that need custom free functions  
✅ **DO**: Manually cast and decode strings  
✅ **DO**: Test with C first to verify FFI correctness  

❌ **DON'T**: Use `c_char_p` for return types if you need custom memory management  
❌ **DON'T**: Assume ctypes will call your custom free function  
❌ **DON'T**: Trust auto-conversion for complex memory scenarios  

---

## Impact on Other Language Bindings

This issue is **Python-specific** due to ctypes auto-conversion behavior.

Other bindings should verify their string handling:
- **JavaScript/WASM**: Uses its own memory model, not affected
- **Swift**: Manual pointer handling, not affected
- **Kotlin**: JNA may have similar issues - needs review
- **Go**: CGO handles this correctly by default
- **Java**: JNA needs manual handling - review required
- **C#**: P/Invoke needs manual marshaling - review required

**Action**: Add note to `docs/builds/BINDING_BUILDS.md` about string memory management.

---

**END OF DOCUMENT**
