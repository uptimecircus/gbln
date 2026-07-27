# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""
GBLN error types.

Provides exception hierarchy for all GBLN operations.
All exceptions inherit from GblnError for easy catching.
"""


class GblnError(Exception):
    """Base exception for all GBLN errors."""

    pass


class ParseError(GblnError):
    """
    Raised when parsing fails.

    Examples:
        - Syntax errors in GBLN input
        - Unexpected characters
        - Unterminated strings
        - Invalid type hints
    """

    pass


class ValidationError(GblnError):
    """
    Raised when validation fails.

    Examples:
        - Integer out of range for type
        - String exceeds maximum length
        - Type mismatch
        - Duplicate keys in object
    """

    pass


class IoError(GblnError):
    """
    Raised when I/O operations fail.

    Examples:
        - File not found
        - Permission denied
        - Compression/decompression errors
        - Invalid file format
    """

    pass


class SerialiseError(GblnError):
    """
    Raised when serialisation fails.

    Examples:
        - Unsupported Python type
        - Value exceeds type limits
        - Invalid configuration
    """

    pass
