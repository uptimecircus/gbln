# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""
GBLN - Goblin Bounded Lean Notation for Python

Type-safe, memory-efficient, LLM-native data format.

Current Status (v0.10.2 BETA):
- ✅ Parse GBLN strings to Python (all types)
- ✅ Serialise values to GBLN (compact and pretty)
- ✅ I/O format support (.io.gbln.xz with XZ compression)
- ✅ Full object and array support
- ✅ Type-safe value construction
- ✅ 8 platforms supported (Linux, macOS, Windows, FreeBSD, Android)
- ✅ 75% test coverage (44 tests passing)

Basic Usage:
    >>> import gbln
    >>>
    >>> # Parse GBLN
    >>> value = gbln.parse('user{id<u32>(12345)name<s64>(Alice)}')
    >>>
    >>> # Write to I/O format (MINI GBLN + XZ compression)
    >>> gbln.write_io(value, 'config.io.gbln.xz')
    >>>
    >>> # Read from I/O format (auto-decompresses)
    >>> value2 = gbln.read_io('config.io.gbln.xz')
    >>>
    >>> # Serialise to string
    >>> compact = gbln.to_string(value)
    >>> pretty = gbln.to_string_pretty(value)

See: https://github.com/gbln-org/gbln-python for documentation
"""

from .config import GblnConfig
from .error import GblnError, IoError, ParseError, SerialiseError, ValidationError
from .io import read_io, write_io
from .parse import parse, parse_file
from .serialise import to_string, to_string_pretty

__version__ = "0.10.2"

__all__ = [
    # Parser
    "parse",
    "parse_file",
    # Serialiser
    "to_string",
    "to_string_pretty",
    # I/O Format
    "write_io",
    "read_io",
    # Config
    "GblnConfig",
    # Errors
    "GblnError",
    "ParseError",
    "ValidationError",
    "IoError",
    "SerialiseError",
    # Version
    "__version__",
]
