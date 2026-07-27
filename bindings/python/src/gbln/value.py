# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""
GBLN value conversion between Python and C.

Converts Python types (dict, list, int, str, etc.) to/from GBLN Value pointers.
Handles automatic type detection and memory management.
"""

import ctypes
import weakref
from typing import Any, Dict, List, Union

from .error import SerialiseError, ValidationError
from .ffi import GblnErrorCode, GblnValue, GblnValueType, _lib

# Type alias for Python values that can be converted to GBLN
PythonValue = Union[None, bool, int, float, str, Dict[str, Any], List[Any]]


class ManagedGblnValue:
    """
    GBLN Value with automatic memory management.

    Uses weakref finaliser to automatically free C memory when Python object
    is garbage collected. Prevents double-free and use-after-free errors.
    """

    def __init__(self, ptr: ctypes.POINTER(GblnValue)) -> None:
        """
        Create managed wrapper for GBLN value pointer.

        Args:
            ptr: Pointer to GblnValue from C FFI.
        """
        self._ptr = ptr
        self._finaliser = weakref.finalize(self, _lib.gbln_value_free, ptr)

    @property
    def ptr(self) -> ctypes.POINTER(GblnValue):
        """
        Get underlying C pointer.

        Raises:
            ValueError: If value has already been freed.

        Returns:
            Pointer to GblnValue.
        """
        if not self._finaliser.alive:
            raise ValueError("GblnValue has been freed")
        return self._ptr

    def __del__(self) -> None:
        """Finaliser handles cleanup automatically."""
        pass


def gbln_to_python(value: ctypes.POINTER(GblnValue)) -> PythonValue:
    """
    Convert GBLN Value to Python value.

    Uses gbln_value_type() for efficient type detection (Ticket #005B).
    Recursively converts GBLN objects and arrays to Python dict/list.
    Handles all GBLN types (integers, floats, strings, bool, null).

    Args:
        value: Pointer to GblnValue from C FFI.

    Returns:
        Python dict, list, or primitive value.

    Raises:
        SerialiseError: If conversion fails or unknown type encountered.
    """
    if not value:
        raise SerialiseError("Null pointer passed to gbln_to_python")

    # NEW: Use gbln_value_type() instead of trying all accessors
    # This is much more efficient - O(1) instead of O(n) type checks
    value_type = _lib.gbln_value_type(value)

    # Handle each type based on discriminant
    if value_type == GblnValueType.NULL:
        return None

    elif value_type == GblnValueType.BOOL:
        ok = ctypes.c_bool(False)
        result = _lib.gbln_value_as_bool(value, ctypes.byref(ok))
        if ok.value:
            return bool(result)
        raise SerialiseError("Failed to extract bool value")

    # Signed integers
    elif value_type == GblnValueType.I8:
        ok = ctypes.c_bool(False)
        result = _lib.gbln_value_as_i8(value, ctypes.byref(ok))
        if ok.value:
            return int(result)
        raise SerialiseError("Failed to extract i8 value")

    elif value_type == GblnValueType.I16:
        ok = ctypes.c_bool(False)
        result = _lib.gbln_value_as_i16(value, ctypes.byref(ok))
        if ok.value:
            return int(result)
        raise SerialiseError("Failed to extract i16 value")

    elif value_type == GblnValueType.I32:
        ok = ctypes.c_bool(False)
        result = _lib.gbln_value_as_i32(value, ctypes.byref(ok))
        if ok.value:
            return int(result)
        raise SerialiseError("Failed to extract i32 value")

    elif value_type == GblnValueType.I64:
        ok = ctypes.c_bool(False)
        result = _lib.gbln_value_as_i64(value, ctypes.byref(ok))
        if ok.value:
            return int(result)
        raise SerialiseError("Failed to extract i64 value")

    # Unsigned integers
    elif value_type == GblnValueType.U8:
        ok = ctypes.c_bool(False)
        result = _lib.gbln_value_as_u8(value, ctypes.byref(ok))
        if ok.value:
            return int(result)
        raise SerialiseError("Failed to extract u8 value")

    elif value_type == GblnValueType.U16:
        ok = ctypes.c_bool(False)
        result = _lib.gbln_value_as_u16(value, ctypes.byref(ok))
        if ok.value:
            return int(result)
        raise SerialiseError("Failed to extract u16 value")

    elif value_type == GblnValueType.U32:
        ok = ctypes.c_bool(False)
        result = _lib.gbln_value_as_u32(value, ctypes.byref(ok))
        if ok.value:
            return int(result)
        raise SerialiseError("Failed to extract u32 value")

    elif value_type == GblnValueType.U64:
        ok = ctypes.c_bool(False)
        result = _lib.gbln_value_as_u64(value, ctypes.byref(ok))
        if ok.value:
            return int(result)
        raise SerialiseError("Failed to extract u64 value")

    # Floats
    elif value_type == GblnValueType.F32:
        ok = ctypes.c_bool(False)
        result = _lib.gbln_value_as_f32(value, ctypes.byref(ok))
        if ok.value:
            return float(result)
        raise SerialiseError("Failed to extract f32 value")

    elif value_type == GblnValueType.F64:
        ok = ctypes.c_bool(False)
        result = _lib.gbln_value_as_f64(value, ctypes.byref(ok))
        if ok.value:
            return float(result)
        raise SerialiseError("Failed to extract f64 value")

    # String
    elif value_type == GblnValueType.STR:
        ok = ctypes.c_bool(False)
        str_ptr = _lib.gbln_value_as_string(value, ctypes.byref(ok))
        if ok.value:
            if str_ptr:
                result = str_ptr.decode("utf-8")
                # NOTE: Don't free - string is owned by the Value
                return result
            return ""
        raise SerialiseError("Failed to extract string value")

    # Array
    elif value_type == GblnValueType.ARRAY:
        result = []
        array_len = _lib.gbln_array_len(value)
        for i in range(array_len):
            elem = _lib.gbln_array_get(value, i)
            if elem:
                result.append(gbln_to_python(elem))
        return result

    # Object - NEW: Use gbln_object_keys() from Ticket #005B
    elif value_type == GblnValueType.OBJECT:
        result = {}
        count = ctypes.c_size_t(0)

        # Get all keys from object
        keys_ptr = _lib.gbln_object_keys(value, ctypes.byref(count))

        if not keys_ptr and count.value > 0:
            raise SerialiseError("Failed to get object keys")

        try:
            # Iterate over keys and get values
            for i in range(count.value):
                # Get key (C string)
                key_cstr = keys_ptr[i]
                if not key_cstr:
                    continue

                key = key_cstr.decode("utf-8")

                # Get value for this key
                val = _lib.gbln_object_get(value, key_cstr)
                if val:
                    result[key] = gbln_to_python(val)
                else:
                    # Key exists but value is null
                    result[key] = None

        finally:
            # Free keys array
            if keys_ptr:
                _lib.gbln_keys_free(keys_ptr, count.value)

        return result

    else:
        raise SerialiseError(f"Unknown value type: {value_type}")


def python_to_gbln(value: PythonValue) -> ctypes.POINTER(GblnValue):
    """
    Convert Python value to GBLN Value.

    Uses gbln_value_new_*() constructors from Ticket #005B.
    Recursively converts Python dict/list to GBLN objects/arrays.
    Automatically selects appropriate integer types based on value ranges.

    Args:
        value: Python dict, list, or primitive value.

    Returns:
        Pointer to GblnValue (managed by caller).

    Raises:
        ValidationError: If value cannot be converted or is out of range.
        TypeError: If value type is not supported.
    """
    # None → Null
    if value is None:
        return _lib.gbln_value_new_null()

    # Bool (check before int, since bool is subclass of int in Python)
    elif isinstance(value, bool):
        return _lib.gbln_value_new_bool(value)

    # Integer → auto-select appropriate size
    elif isinstance(value, int):
        # Select smallest type that fits the value
        if -128 <= value <= 127:
            return _lib.gbln_value_new_i8(ctypes.c_int8(value))
        elif -32768 <= value <= 32767:
            return _lib.gbln_value_new_i16(ctypes.c_int16(value))
        elif -2147483648 <= value <= 2147483647:
            return _lib.gbln_value_new_i32(ctypes.c_int32(value))
        elif -9223372036854775808 <= value <= 9223372036854775807:
            return _lib.gbln_value_new_i64(ctypes.c_int64(value))
        # Try unsigned if value is positive and doesn't fit in i64
        elif 0 <= value <= 255:
            return _lib.gbln_value_new_u8(ctypes.c_uint8(value))
        elif 0 <= value <= 65535:
            return _lib.gbln_value_new_u16(ctypes.c_uint16(value))
        elif 0 <= value <= 4294967295:
            return _lib.gbln_value_new_u32(ctypes.c_uint32(value))
        elif 0 <= value <= 18446744073709551615:
            return _lib.gbln_value_new_u64(ctypes.c_uint64(value))
        else:
            raise ValidationError(f"Integer value out of range: {value}")

    # Float → use f64 for precision
    elif isinstance(value, float):
        return _lib.gbln_value_new_f64(ctypes.c_double(value))

    # String → auto-select size based on length
    elif isinstance(value, str):
        char_count = len(value)  # UTF-8 character count

        # Select smallest string type that fits
        if char_count <= 64:
            max_len = 64
        elif char_count <= 256:
            max_len = 256
        elif char_count <= 1024:
            max_len = 1024
        else:
            raise ValidationError(
                f"String too long: {char_count} characters (max 1024)"
            )

        # Convert to UTF-8 bytes
        utf8_bytes = value.encode("utf-8")
        result = _lib.gbln_value_new_str(utf8_bytes, max_len)

        if not result:
            raise ValidationError(f"Failed to create string value")

        return result

    # Dict → Object
    elif isinstance(value, dict):
        # Create empty object
        obj = _lib.gbln_value_new_object()
        if not obj:
            raise ValidationError("Failed to create object")

        # Insert each key-value pair
        for key, val in value.items():
            if not isinstance(key, str):
                # Free object before raising error
                _lib.gbln_value_free(obj)
                raise TypeError(
                    f"Object keys must be strings, got {type(key).__name__}"
                )

            # Convert key to UTF-8
            key_bytes = key.encode("utf-8")

            # Convert value recursively
            try:
                gbln_val = python_to_gbln(val)
            except Exception:
                # Free object if value conversion fails
                _lib.gbln_value_free(obj)
                raise

            # Insert into object (ownership of gbln_val transfers to obj)
            err = _lib.gbln_object_insert(obj, key_bytes, gbln_val)

            if err != GblnErrorCode.OK:
                # If insert failed, gbln_val was NOT transferred, so free it
                _lib.gbln_value_free(gbln_val)
                # Also free the object
                _lib.gbln_value_free(obj)
                if err == GblnErrorCode.ERROR_DUPLICATE_KEY:
                    raise ValidationError(f"Duplicate key: {key}")
                else:
                    raise ValidationError(
                        f"Failed to insert key '{key}': error code {err}"
                    )

        return obj

    # List → Array
    elif isinstance(value, list):
        # Create empty array
        arr = _lib.gbln_value_new_array()
        if not arr:
            raise ValidationError("Failed to create array")

        # Push each element
        for item in value:
            # Convert element recursively
            try:
                gbln_item = python_to_gbln(item)
            except Exception:
                # Free array if item conversion fails
                _lib.gbln_value_free(arr)
                raise

            # Push to array (ownership of gbln_item transfers to arr)
            err = _lib.gbln_array_push(arr, gbln_item)

            if err != GblnErrorCode.OK:
                # If push failed, gbln_item was NOT transferred, so free it
                _lib.gbln_value_free(gbln_item)
                # Also free the array
                _lib.gbln_value_free(arr)
                raise ValidationError(f"Failed to push array element: error code {err}")

        return arr

    else:
        raise TypeError(f"Unsupported type for GBLN conversion: {type(value).__name__}")


__all__ = ["ManagedGblnValue", "gbln_to_python", "python_to_gbln", "PythonValue"]
