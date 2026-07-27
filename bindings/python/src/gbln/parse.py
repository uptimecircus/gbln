# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""
GBLN parser API.

Provides functions to parse GBLN strings and files into Python values.
"""

import ctypes
from pathlib import Path
from typing import Any, Union

from .error import ParseError
from .ffi import GblnErrorCode, GblnValue, _lib
from .value import ManagedGblnValue, gbln_to_python


def parse(gbln_string: str) -> Any:
    """
    Parse GBLN string to Python value.

    Args:
        gbln_string: GBLN-formatted string.

    Returns:
        Python dict, list, or primitive value.

    Raises:
        ParseError: If parsing fails.
        TypeError: If input is not a string.

    Example:
        >>> data = parse('user{id<u32>(123)name<s32>(Alice)}')
        >>> print(data)
        # Note: Current limitation - object parsing incomplete
        # Will be fixed after C FFI extension
    """
    if not isinstance(gbln_string, str):
        raise TypeError(f"Expected str, got {type(gbln_string).__name__}")

    # Convert Python string to C string (UTF-8)
    c_input = gbln_string.encode("utf-8")

    # Prepare output pointer
    value_ptr = ctypes.POINTER(GblnValue)()

    # Call C function
    error_code = _lib.gbln_parse(c_input, ctypes.byref(value_ptr))

    # Check for errors
    if error_code != GblnErrorCode.OK:
        # Get error message (c_void_p)
        error_msg_ptr = _lib.gbln_last_error_message()
        if error_msg_ptr:
            c_str = ctypes.cast(error_msg_ptr, ctypes.c_char_p)
            error_msg = c_str.value.decode("utf-8")
        else:
            error_msg = "Parse failed"

        # Get suggestion if available (c_void_p)
        suggestion_ptr = _lib.gbln_last_error_suggestion()
        if suggestion_ptr:
            c_str = ctypes.cast(suggestion_ptr, ctypes.c_char_p)
            suggestion = c_str.value.decode("utf-8")
        else:
            suggestion = None

        # Free error strings
        if error_msg_ptr:
            _lib.gbln_string_free(error_msg_ptr)
        if suggestion_ptr:
            _lib.gbln_string_free(suggestion_ptr)

        # Build error message
        full_error = error_msg
        if suggestion:
            full_error += f"\n\nSuggestion: {suggestion}"

        raise ParseError(full_error)

    # Wrap in managed value for automatic cleanup
    managed_value = ManagedGblnValue(value_ptr)

    # Convert to Python
    return gbln_to_python(managed_value.ptr)


def parse_file(file_path: Union[str, Path]) -> Any:
    """
    Parse GBLN file to Python value.

    Args:
        file_path: Path to .gbln file.

    Returns:
        Python dict, list, or primitive value.

    Raises:
        ParseError: If parsing fails.
        FileNotFoundError: If file doesn't exist.
        IOError: If file cannot be read.

    Example:
        >>> config = parse_file('config.gbln')
        >>> print(config)
        # Note: Current limitation - object parsing incomplete
    """
    path = Path(file_path)

    if not path.exists():
        raise FileNotFoundError(f"File not found: {path}")

    if not path.is_file():
        raise IOError(f"Not a file: {path}")

    try:
        content = path.read_text(encoding="utf-8")
    except Exception as e:
        raise IOError(f"Failed to read file {path}: {e}") from e

    return parse(content)


__all__ = ["parse", "parse_file"]
