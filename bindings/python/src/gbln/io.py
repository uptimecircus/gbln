# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""
GBLN I/O format functions.

Provides write_io and read_io for creating and reading GBLN I/O format files (.io.gbln.xz).
"""

import ctypes
from pathlib import Path
from typing import Any, Union

from .config import GblnConfig
from .error import IoError
from .ffi import GblnConfig as CConfig
from .ffi import GblnErrorCode, GblnValue, _lib


def write_io(
    value: Any, path: Union[str, Path], config: Union[GblnConfig, None] = None
) -> None:
    """
    Write GBLN value to I/O format file.

    This function serialises the value according to the configuration and writes
    it to the specified file. The file extension and compression are determined
    by the config settings.

    File Extensions:
        - `.io.gbln.xz`: MINI GBLN + XZ compression (compress=True)
        - `.io.gbln`: MINI GBLN without compression (compress=False, mini_mode=True)
        - `.gbln`: Pretty-printed source format (mini_mode=False)

    Args:
        value: GBLN value to write
        path: File path (string or Path object)
        config: I/O configuration (if None, uses default io_format())

    Raises:
        IoError: On file write failure
        ValueError: If value is None

    Examples:
        >>> import gbln
        >>> value = gbln.parse("user{id<u32>(12345)name<s64>(Alice)}")
        >>>
        >>> # Write with default I/O config (MINI + XZ compressed)
        >>> gbln.write_io(value, "config.io.gbln.xz")
        >>>
        >>> # Write with custom config
        >>> config = gbln.GblnConfig(compress=False)
        >>> gbln.write_io(value, "config.io.gbln", config)
    """
    if value is None:
        raise ValueError("Value cannot be None")

    if not isinstance(value, Value):
        raise TypeError(f"Expected Value, got {type(value).__name__}")

    # Convert path to string
    path_str = str(path)
    path_bytes = path_str.encode("utf-8")

    # Create C config if needed
    if config is None:
        c_config = _lib.gbln_config_new_io()
    else:
        c_config = _lib.gbln_config_new(
            config.mini_mode,
            config.compress,
            config.compression_level,
            config.indent,
            config.strip_comments,
        )

    try:
        # Call C FFI
        err = _lib.gbln_write_io(value._ptr, path_bytes, c_config)

        if err != GblnErrorCode.OK:
            # Get error message
            msg_ptr = _lib.gbln_last_error_message()
            if msg_ptr:
                msg = ctypes.cast(msg_ptr, ctypes.c_char_p).value.decode("utf-8")
                _lib.gbln_string_free(msg_ptr)
            else:
                msg = f"I/O error (code {err})"

            raise IoError(msg)

    finally:
        # Free C config
        _lib.gbln_config_free(c_config)


def read_io(path: Union[str, Path]) -> Any:
    """
    Read GBLN file from I/O format.

    This function reads a file and automatically detects if it's XZ compressed.
    The content is then parsed into a GBLN value.

    Auto-Detection:
        The function checks for XZ magic bytes (FD 37 7A 58 5A 00) and automatically
        decompresses if detected.

    Args:
        path: File path (string or Path object)

    Returns:
        Parsed GBLN value

    Raises:
        IoError: On file read failure
        ParseError: On invalid GBLN content

    Examples:
        >>> import gbln
        >>>
        >>> # Reads and auto-decompresses if .xz
        >>> value = gbln.read_io("config.io.gbln.xz")
        >>>
        >>> # Also works with uncompressed files
        >>> value = gbln.read_io("config.io.gbln")
    """
    # Convert path to string
    path_str = str(path)
    path_bytes = path_str.encode("utf-8")

    # Prepare output pointer
    out_value = ctypes.POINTER(GblnValue)()

    # Call C FFI
    err = _lib.gbln_read_io(path_bytes, ctypes.byref(out_value))

    if err != GblnErrorCode.OK:
        # Get error message
        msg_ptr = _lib.gbln_last_error_message()
        if msg_ptr:
            msg = ctypes.cast(msg_ptr, ctypes.c_char_p).value.decode("utf-8")
            _lib.gbln_string_free(msg_ptr)
        else:
            msg = f"I/O error (code {err})"

        raise IoError(msg)

    # Wrap in Value object
    return Value(out_value)
