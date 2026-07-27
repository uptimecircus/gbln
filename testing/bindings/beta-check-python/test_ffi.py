# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""
GBLN BETA Certification - FFI Tests Template
Based on Python binding v0.9.0

Tests that C FFI library loads correctly and has required functions.
Adapt to language-specific FFI/JNI/native interop patterns.
"""

import pytest
from gbln.ffi import _lib


class TestFfiLoading:
    """Test that FFI library loads correctly."""

    def test_library_loaded(self):
        """Library should be loaded."""
        assert _lib is not None

    def test_library_has_parse_function(self):
        """Library should have gbln_parse function."""
        assert hasattr(_lib, "gbln_parse")

    def test_library_has_to_string_function(self):
        """Library should have gbln_to_string function."""
        assert hasattr(_lib, "gbln_to_string")

    def test_library_has_value_free_function(self):
        """Library should have gbln_value_free function."""
        assert hasattr(_lib, "gbln_value_free")
