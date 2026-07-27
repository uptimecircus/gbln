# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""
GBLN serialiser API.

Provides functions to serialise Python values to GBLN strings.
"""

import ctypes
from typing import Any

from .error import SerialiseError
from .ffi import GblnValue, _lib
from .value import ManagedGblnValue, PythonValue, python_to_gbln


def to_string(value: PythonValue, *, mini: bool = True) -> str:
    """
    Serialise Python value to GBLN string.

    Now supports direct Python-to-GBLN conversion (Ticket #005B)!
    Accepts Python dict, list, int, float, str, bool, None.

    Args:
        value: Python dict, list, or primitive value.
        mini: If True, use MINI GBLN (no whitespace). Default: True.

    Returns:
        GBLN-formatted string.

    Raises:
        SerialiseError: If serialisation fails.
        ValidationError: If value is out of range or invalid.
        TypeError: If value type is not supported.

    Example:
        >>> data = {'user': {'id': 123, 'name': 'Alice'}}
        >>> gbln = to_string(data)
        >>> print(gbln)
        user{id<i8>(123)name<s64>(Alice)}
    """
    # Convert Python value to GBLN (or use existing GblnValue)
    if isinstance(value, ManagedGblnValue):
        # Already a GBLN value (from parse)
        gbln_value = value
    else:
        # Convert Python → GBLN
        gbln_ptr = python_to_gbln(value)
        gbln_value = ManagedGblnValue(gbln_ptr)

    # Call appropriate C function
    if mini:
        c_str_ptr = _lib.gbln_to_string(gbln_value.ptr)
    else:
        c_str_ptr = _lib.gbln_to_string_pretty(gbln_value.ptr)

    if not c_str_ptr:
        raise SerialiseError("Serialisation failed (null pointer returned)")

    # Convert to Python string
    try:
        # Manually cast c_void_p to c_char_p and decode
        c_str = ctypes.cast(c_str_ptr, ctypes.c_char_p)
        result = c_str.value.decode("utf-8")
    finally:
        # Free C string using our custom free function
        _lib.gbln_string_free(c_str_ptr)

    return result


def to_string_pretty(value: PythonValue) -> str:
    """
    Serialise Python value to pretty-printed GBLN string.

    Now supports direct Python-to-GBLN conversion (Ticket #005B)!
    Accepts Python dict, list, int, float, str, bool, None.

    Args:
        value: Python dict, list, or primitive value.

    Returns:
        Pretty-printed GBLN string with 2-space indentation.

    Raises:
        SerialiseError: If serialisation fails.
        ValidationError: If value is out of range or invalid.
        TypeError: If value type is not supported.

    Example:
        >>> data = {'server': {'host': 'localhost', 'port': 8080}}
        >>> print(to_string_pretty(data))
        server{
          host<s64>(localhost)
          port<u16>(8080)
        }
    """
    return to_string(value, mini=False)


__all__ = ["to_string", "to_string_pretty"]
