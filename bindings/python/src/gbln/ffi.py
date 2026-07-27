# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""
GBLN FFI layer using ctypes.

Loads libgbln shared library and provides typed wrappers for all C functions.
Handles platform-specific library loading and memory management.
"""

import ctypes
import os
import platform
import sys
from pathlib import Path
from typing import Optional

from .error import GblnError


# Error codes from gbln.h
class GblnErrorCode:
    """C-compatible error codes from libgbln."""

    OK = 0
    ERROR_UNEXPECTED_CHAR = 1
    ERROR_UNTERMINATED_STRING = 2
    ERROR_UNEXPECTED_TOKEN = 3
    ERROR_UNEXPECTED_EOF = 4
    ERROR_INVALID_SYNTAX = 5
    ERROR_INT_OUT_OF_RANGE = 6
    ERROR_STRING_TOO_LONG = 7
    ERROR_TYPE_MISMATCH = 8
    ERROR_INVALID_TYPE_HINT = 9
    ERROR_DUPLICATE_KEY = 10
    ERROR_NULL_POINTER = 11
    ERROR_IO = 12


# Opaque pointer types
class GblnValue(ctypes.Structure):
    """Opaque pointer to GBLN value (from C FFI)."""

    pass


def _find_library() -> Optional[Path]:
    """
    Locate libgbln shared library.

    Search order:
    1. GBLN_LIBRARY_PATH environment variable
    2. Alongside Python package (bundled in wheel)
    3. core/ffi/libs/{platform}/ (pre-built committed libraries)
    4. System library paths

    Returns:
        Path to library file, or None if not found.
    """
    # Determine platform-specific library directory and name
    system = platform.system()
    machine = platform.machine()

    # Map platform to library directory in core/ffi/libs/
    if system == "Linux":
        if machine in ("x86_64", "AMD64"):
            lib_dir = "linux-x64"
            lib_name = "libgbln.so"
        elif machine in ("aarch64", "arm64"):
            lib_dir = "linux-arm64"
            lib_name = "libgbln.so"
        else:
            lib_dir = None
            lib_name = "libgbln.so"
    elif system == "Darwin":  # macOS
        if machine == "arm64":
            lib_dir = "macos-arm64"
            lib_name = "libgbln.dylib"
        elif machine in ("x86_64", "AMD64"):
            lib_dir = "macos-x64"
            lib_name = "libgbln.dylib"
        else:
            lib_dir = None
            lib_name = "libgbln.dylib"
    elif system == "Windows":
        if machine in ("AMD64", "x86_64"):
            lib_dir = "windows-x64"
            lib_name = "gbln.dll"
        else:
            lib_dir = None
            lib_name = "gbln.dll"
    elif system == "FreeBSD":
        if machine == "amd64":
            lib_dir = "freebsd-x64"
            lib_name = "libgbln.so"
        elif machine == "arm64":
            lib_dir = "freebsd-arm64"
            lib_name = "libgbln.so"
        else:
            lib_dir = None
            lib_name = "libgbln.so"
    else:
        # Android or other
        lib_dir = None
        lib_name = "libgbln.so"

    # 1. Try environment variable first
    env_path = os.environ.get("GBLN_LIBRARY_PATH")
    if env_path:
        lib_path = Path(env_path)
        if lib_path.exists() and lib_path.is_file():
            return lib_path

    # 2. Try alongside package (bundled in wheel)
    package_dir = Path(
        __file__
    ).parent.resolve()  # resolve() to handle symlinks and relative paths
    lib_path = package_dir / lib_name
    if lib_path.exists():
        return lib_path

    # 3. Try core/ffi/libs/{platform}/ (pre-built committed libraries)
    # bindings/python/src/gbln/ffi.py -> ../../../../core/ffi/libs/{platform}/
    # Path: package_dir=src/gbln/ -> src/ -> bindings/python/ -> bindings/ -> GBLN/ (root)
    if lib_dir:
        # package_dir is already src/gbln/ (from Path(__file__).parent.resolve())
        # Need 4 more .parent calls to reach repository root
        libs_base = package_dir.parent.parent.parent.parent / "core" / "ffi" / "libs"
        lib_path = libs_base / lib_dir / lib_name
        if lib_path.exists():
            return lib_path

    # 4. Try system paths (ctypes.util.find_library)
    from ctypes.util import find_library

    for name in ["gbln", "libgbln"]:
        system_lib = find_library(name)
        if system_lib:
            return Path(system_lib)

    return None


def _load_library() -> ctypes.CDLL:
    """
    Load libgbln shared library.

    Raises:
        GblnError: If library cannot be found or loaded.

    Returns:
        ctypes.CDLL instance for libgbln.
    """
    lib_path = _find_library()

    if lib_path is None:
        platform_info = f"{sys.platform}-{platform.machine()}"

        supported_platforms = [
            "FreeBSD (x86_64, arm64)",
            "Linux (x86_64, arm64)",
            "macOS (x86_64, arm64)",
            "Windows (x86_64)",
            "iOS (arm64)",
            "Android (arm64, x86_64)",
        ]

        error_msg = f"""
No precompiled binary available for {platform_info}

GBLN supports the following platforms:
{chr(10).join("  - " + p for p in supported_platforms)}

To build from source for your platform:
  See: https://github.com/gbln-org/gbln-python#building-from-source

Or file an issue to request official support:
  https://github.com/gbln-org/gbln-python/issues
"""
        raise GblnError(error_msg.strip())

    try:
        return ctypes.CDLL(str(lib_path))
    except OSError as e:
        raise GblnError(f"Failed to load library from {lib_path}: {e}") from e


# Load library once at module import
_lib = _load_library()


# Define function signatures
# gbln_parse
_lib.gbln_parse.argtypes = [ctypes.c_char_p, ctypes.POINTER(ctypes.POINTER(GblnValue))]
_lib.gbln_parse.restype = ctypes.c_int

# gbln_value_free
_lib.gbln_value_free.argtypes = [ctypes.POINTER(GblnValue)]
_lib.gbln_value_free.restype = None

# gbln_to_string
# NOTE: Use c_void_p instead of c_char_p to prevent ctypes from auto-freeing
# the string. We must manually free with gbln_string_free().
_lib.gbln_to_string.argtypes = [ctypes.POINTER(GblnValue)]
_lib.gbln_to_string.restype = ctypes.c_void_p

# gbln_to_string_pretty
_lib.gbln_to_string_pretty.argtypes = [ctypes.POINTER(GblnValue)]
_lib.gbln_to_string_pretty.restype = ctypes.c_void_p

# gbln_string_free
_lib.gbln_string_free.argtypes = [ctypes.c_void_p]
_lib.gbln_string_free.restype = None

# gbln_last_error_message
_lib.gbln_last_error_message.argtypes = []
_lib.gbln_last_error_message.restype = ctypes.c_void_p

# gbln_last_error_suggestion
_lib.gbln_last_error_suggestion.argtypes = []
_lib.gbln_last_error_suggestion.restype = ctypes.c_void_p

# gbln_object_get
_lib.gbln_object_get.argtypes = [ctypes.POINTER(GblnValue), ctypes.c_char_p]
_lib.gbln_object_get.restype = ctypes.POINTER(GblnValue)

# gbln_array_len
_lib.gbln_array_len.argtypes = [ctypes.POINTER(GblnValue)]
_lib.gbln_array_len.restype = ctypes.c_size_t

# gbln_array_get
_lib.gbln_array_get.argtypes = [ctypes.POINTER(GblnValue), ctypes.c_size_t]
_lib.gbln_array_get.restype = ctypes.POINTER(GblnValue)

# Value accessors - integers
_lib.gbln_value_as_i8.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.POINTER(ctypes.c_bool),
]
_lib.gbln_value_as_i8.restype = ctypes.c_int8

_lib.gbln_value_as_i16.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.POINTER(ctypes.c_bool),
]
_lib.gbln_value_as_i16.restype = ctypes.c_int16

_lib.gbln_value_as_i32.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.POINTER(ctypes.c_bool),
]
_lib.gbln_value_as_i32.restype = ctypes.c_int32

_lib.gbln_value_as_i64.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.POINTER(ctypes.c_bool),
]
_lib.gbln_value_as_i64.restype = ctypes.c_int64

_lib.gbln_value_as_u8.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.POINTER(ctypes.c_bool),
]
_lib.gbln_value_as_u8.restype = ctypes.c_uint8

_lib.gbln_value_as_u16.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.POINTER(ctypes.c_bool),
]
_lib.gbln_value_as_u16.restype = ctypes.c_uint16

_lib.gbln_value_as_u32.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.POINTER(ctypes.c_bool),
]
_lib.gbln_value_as_u32.restype = ctypes.c_uint32

_lib.gbln_value_as_u64.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.POINTER(ctypes.c_bool),
]
_lib.gbln_value_as_u64.restype = ctypes.c_uint64

# Value accessors - floats
_lib.gbln_value_as_f32.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.POINTER(ctypes.c_bool),
]
_lib.gbln_value_as_f32.restype = ctypes.c_float

_lib.gbln_value_as_f64.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.POINTER(ctypes.c_bool),
]
_lib.gbln_value_as_f64.restype = ctypes.c_double

# Value accessors - string
_lib.gbln_value_as_string.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.POINTER(ctypes.c_bool),
]
_lib.gbln_value_as_string.restype = ctypes.c_char_p

# Value accessors - bool
_lib.gbln_value_as_bool.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.POINTER(ctypes.c_bool),
]
_lib.gbln_value_as_bool.restype = ctypes.c_bool

# Value accessors - null check
_lib.gbln_value_is_null.argtypes = [ctypes.POINTER(GblnValue)]
_lib.gbln_value_is_null.restype = ctypes.c_bool


# ============================================================================
# NEW: C FFI Extensions from Ticket #005B (2025-11-27)
# ============================================================================


# Value type enum (corresponds to C enum GblnValueType)
class GblnValueType:
    """Value type enumeration from C FFI."""

    I8 = 0
    I16 = 1
    I32 = 2
    I64 = 3
    U8 = 4
    U16 = 5
    U32 = 6
    U64 = 7
    F32 = 8
    F64 = 9
    STR = 10
    BOOL = 11
    NULL = 12
    OBJECT = 13
    ARRAY = 14


# Type introspection
_lib.gbln_value_type.argtypes = [ctypes.POINTER(GblnValue)]
_lib.gbln_value_type.restype = ctypes.c_int

# Object operations
_lib.gbln_object_len.argtypes = [ctypes.POINTER(GblnValue)]
_lib.gbln_object_len.restype = ctypes.c_size_t

_lib.gbln_object_keys.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.POINTER(ctypes.c_size_t),
]
_lib.gbln_object_keys.restype = ctypes.POINTER(ctypes.c_char_p)

_lib.gbln_keys_free.argtypes = [ctypes.POINTER(ctypes.c_char_p), ctypes.c_size_t]
_lib.gbln_keys_free.restype = None

_lib.gbln_object_insert.argtypes = [
    ctypes.POINTER(GblnValue),
    ctypes.c_char_p,
    ctypes.POINTER(GblnValue),
]
_lib.gbln_object_insert.restype = ctypes.c_int

# Value constructors - integers
_lib.gbln_value_new_i8.argtypes = [ctypes.c_int8]
_lib.gbln_value_new_i8.restype = ctypes.POINTER(GblnValue)

_lib.gbln_value_new_i16.argtypes = [ctypes.c_int16]
_lib.gbln_value_new_i16.restype = ctypes.POINTER(GblnValue)

_lib.gbln_value_new_i32.argtypes = [ctypes.c_int32]
_lib.gbln_value_new_i32.restype = ctypes.POINTER(GblnValue)

_lib.gbln_value_new_i64.argtypes = [ctypes.c_int64]
_lib.gbln_value_new_i64.restype = ctypes.POINTER(GblnValue)

_lib.gbln_value_new_u8.argtypes = [ctypes.c_uint8]
_lib.gbln_value_new_u8.restype = ctypes.POINTER(GblnValue)

_lib.gbln_value_new_u16.argtypes = [ctypes.c_uint16]
_lib.gbln_value_new_u16.restype = ctypes.POINTER(GblnValue)

_lib.gbln_value_new_u32.argtypes = [ctypes.c_uint32]
_lib.gbln_value_new_u32.restype = ctypes.POINTER(GblnValue)

_lib.gbln_value_new_u64.argtypes = [ctypes.c_uint64]
_lib.gbln_value_new_u64.restype = ctypes.POINTER(GblnValue)

# Value constructors - floats
_lib.gbln_value_new_f32.argtypes = [ctypes.c_float]
_lib.gbln_value_new_f32.restype = ctypes.POINTER(GblnValue)

_lib.gbln_value_new_f64.argtypes = [ctypes.c_double]
_lib.gbln_value_new_f64.restype = ctypes.POINTER(GblnValue)

# Value constructors - string
_lib.gbln_value_new_str.argtypes = [ctypes.c_char_p, ctypes.c_size_t]
_lib.gbln_value_new_str.restype = ctypes.POINTER(GblnValue)

# Value constructors - bool
_lib.gbln_value_new_bool.argtypes = [ctypes.c_bool]
_lib.gbln_value_new_bool.restype = ctypes.POINTER(GblnValue)

# Value constructors - null
_lib.gbln_value_new_null.argtypes = []
_lib.gbln_value_new_null.restype = ctypes.POINTER(GblnValue)

# Value constructors - object
_lib.gbln_value_new_object.argtypes = []
_lib.gbln_value_new_object.restype = ctypes.POINTER(GblnValue)

# Value constructors - array
_lib.gbln_value_new_array.argtypes = []
_lib.gbln_value_new_array.restype = ctypes.POINTER(GblnValue)

# Array operations
_lib.gbln_array_push.argtypes = [ctypes.POINTER(GblnValue), ctypes.POINTER(GblnValue)]
_lib.gbln_array_push.restype = ctypes.c_int


# --- I/O Format Functions (Ticket #005C) ---


# Opaque pointer type for GblnConfig
class GblnConfig(ctypes.Structure):
    """Opaque pointer to GBLN configuration (from C FFI)."""

    pass


# Config creation
_lib.gbln_config_new_io.argtypes = []
_lib.gbln_config_new_io.restype = ctypes.POINTER(GblnConfig)

_lib.gbln_config_new_source.argtypes = []
_lib.gbln_config_new_source.restype = ctypes.POINTER(GblnConfig)

_lib.gbln_config_new.argtypes = [
    ctypes.c_bool,  # mini_mode
    ctypes.c_bool,  # compress
    ctypes.c_uint8,  # compression_level
    ctypes.c_size_t,  # indent
    ctypes.c_bool,  # strip_comments
]
_lib.gbln_config_new.restype = ctypes.POINTER(GblnConfig)

_lib.gbln_config_free.argtypes = [ctypes.POINTER(GblnConfig)]
_lib.gbln_config_free.restype = None

# Config getters
_lib.gbln_config_get_mini_mode.argtypes = [ctypes.POINTER(GblnConfig)]
_lib.gbln_config_get_mini_mode.restype = ctypes.c_bool

_lib.gbln_config_get_compress.argtypes = [ctypes.POINTER(GblnConfig)]
_lib.gbln_config_get_compress.restype = ctypes.c_bool

_lib.gbln_config_get_compression_level.argtypes = [ctypes.POINTER(GblnConfig)]
_lib.gbln_config_get_compression_level.restype = ctypes.c_uint8

_lib.gbln_config_get_indent.argtypes = [ctypes.POINTER(GblnConfig)]
_lib.gbln_config_get_indent.restype = ctypes.c_size_t

_lib.gbln_config_get_strip_comments.argtypes = [ctypes.POINTER(GblnConfig)]
_lib.gbln_config_get_strip_comments.restype = ctypes.c_bool

# Config setters
_lib.gbln_config_set_mini_mode.argtypes = [ctypes.POINTER(GblnConfig), ctypes.c_bool]
_lib.gbln_config_set_mini_mode.restype = None

_lib.gbln_config_set_compress.argtypes = [ctypes.POINTER(GblnConfig), ctypes.c_bool]
_lib.gbln_config_set_compress.restype = None

_lib.gbln_config_set_compression_level.argtypes = [
    ctypes.POINTER(GblnConfig),
    ctypes.c_uint8,
]
_lib.gbln_config_set_compression_level.restype = None

_lib.gbln_config_set_indent.argtypes = [ctypes.POINTER(GblnConfig), ctypes.c_size_t]
_lib.gbln_config_set_indent.restype = None

_lib.gbln_config_set_strip_comments.argtypes = [
    ctypes.POINTER(GblnConfig),
    ctypes.c_bool,
]
_lib.gbln_config_set_strip_comments.restype = None

# I/O functions
_lib.gbln_write_io.argtypes = [
    ctypes.POINTER(GblnValue),  # value
    ctypes.c_char_p,  # path
    ctypes.POINTER(GblnConfig),  # config (nullable)
]
_lib.gbln_write_io.restype = ctypes.c_int

_lib.gbln_read_io.argtypes = [
    ctypes.c_char_p,  # path
    ctypes.POINTER(ctypes.POINTER(GblnValue)),  # out_value
]
_lib.gbln_read_io.restype = ctypes.c_int


# Export library and types
__all__ = ["_lib", "GblnValue", "GblnConfig", "GblnErrorCode", "GblnValueType"]
