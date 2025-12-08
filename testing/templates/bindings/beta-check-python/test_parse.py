# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""
GBLN BETA Certification - Parse Tests Template
Based on Python binding v0.9.0 (45/45 tests passing)

This template defines the mandatory parsing tests for BETA certification.
Adapt syntax to target language whilst maintaining test coverage.
"""

import pytest

from gbln import ParseError, parse


class TestParsePrimitives:
    """Test parsing of primitive values."""

    def test_parse_integer_i32(self):
        """Parse i32 integer."""
        result = parse("<i32>(42)")
        assert result == 42

    def test_parse_integer_negative(self):
        """Parse negative integer."""
        result = parse("<i32>(-123)")
        assert result == -123

    def test_parse_integer_u32(self):
        """Parse u32 unsigned integer."""
        result = parse("<u32>(12345)")
        assert result == 12345

    def test_parse_float_f32(self):
        """Parse f32 float."""
        result = parse("<f32>(3.14)")
        assert abs(result - 3.14) < 0.01

    def test_parse_float_f64(self):
        """Parse f64 float."""
        result = parse("<f64>(3.141592653589793)")
        assert abs(result - 3.141592653589793) < 0.0000001

    def test_parse_string(self):
        """Parse string."""
        result = parse("<s32>(Hello World)")
        assert result == "Hello World"

    def test_parse_bool_true(self):
        """Parse boolean true."""
        result = parse("<b>(t)")
        assert result is True

    def test_parse_bool_false(self):
        """Parse boolean false."""
        result = parse("<b>(f)")
        assert result is False

    def test_parse_bool_verbose_true(self):
        """Parse boolean with verbose syntax."""
        result = parse("<b>(true)")
        assert result is True

    def test_parse_bool_verbose_false(self):
        """Parse boolean with verbose syntax."""
        result = parse("<b>(false)")
        assert result is False

    def test_parse_null(self):
        """Parse null value."""
        result = parse("<n>()")
        assert result is None


class TestParseErrors:
    """Test error handling."""

    def test_parse_invalid_syntax(self):
        """Invalid syntax raises ParseError."""
        with pytest.raises(ParseError):
            parse("<i32>(not_a_number)")

    def test_parse_empty_string(self):
        """Empty string raises ParseError."""
        with pytest.raises(ParseError):
            parse("")

    def test_parse_unterminated(self):
        """Unterminated value raises ParseError."""
        with pytest.raises(ParseError):
            parse("<i32>(42")

    def test_parse_invalid_type_hint(self):
        """Invalid type hint raises ParseError."""
        with pytest.raises(ParseError):
            parse("<invalid>(42)")

    def test_parse_integer_out_of_range_i8(self):
        """Integer out of range raises ParseError."""
        with pytest.raises(ParseError):
            parse("<i8>(999)")  # i8 max is 127

    def test_parse_string_too_long(self):
        """String exceeding max length raises ParseError."""
        long_string = "x" * 100
        with pytest.raises(ParseError):
            parse(f"<s8>({long_string})")  # s8 max is 8 chars


class TestParseNonAscii:
    """Test UTF-8 support."""

    def test_parse_utf8_string(self):
        """Parse UTF-8 string."""
        result = parse("<s32>(Привет мир)")
        assert result == "Привет мир"

    def test_parse_emoji(self):
        """Parse string with emoji."""
        result = parse("<s16>(Hello 🔥)")
        assert result == "Hello 🔥"

    def test_parse_chinese(self):
        """Parse Chinese characters."""
        result = parse("<s16>(北京)")
        assert result == "北京"


class TestParseTypeNotString:
    """Test TypeError for non-string input."""

    def test_parse_none_raises_type_error(self):
        """Passing None raises TypeError."""
        with pytest.raises(TypeError):
            parse(None)  # type: ignore

    def test_parse_int_raises_type_error(self):
        """Passing int raises TypeError."""
        with pytest.raises(TypeError):
            parse(42)  # type: ignore

    def test_parse_bytes_raises_type_error(self):
        """Passing bytes raises TypeError."""
        with pytest.raises(TypeError):
            parse(b"<i32>(42)")  # type: ignore


class TestGeneralFunction:
    """General function test - MANDATORY for BETA certification."""

    def test_general_function(self):
        """
        General Function Test (BETA Certification #900)

        Verifies complete round-trip functionality:
        1. Parse GBLN input
        2. Access all values with correct types
        3. Serialise back to GBLN
        4. Re-parse serialised output
        5. Verify values unchanged
        """
        # Input GBLN
        input_gbln = """
        user{
            id<u32>(12345)
            name<s64>(Alice Johnson)
            age<i8>(30)
            active<b>(true)
            scores<u8>[95 87 92]
        }
        """

        # Step 1: Parse
        data = parse(input_gbln)

        # Step 2: Verify values with correct types
        assert data["user"]["id"] == 12345
        assert data["user"]["name"] == "Alice Johnson"
        assert data["user"]["age"] == 30
        assert data["user"]["active"] is True
        assert data["user"]["scores"] == [95, 87, 92]

        # Step 3: Serialise back to GBLN (compact mode)
        from gbln import to_string

        output = to_string(data)

        # Step 4: Re-parse serialised output
        data2 = parse(output)

        # Step 5: Verify values unchanged after round-trip
        assert data2["user"]["id"] == data["user"]["id"]
        assert data2["user"]["name"] == data["user"]["name"]
        assert data2["user"]["age"] == data["user"]["age"]
        assert data2["user"]["active"] == data["user"]["active"]
        assert data2["user"]["scores"] == data["user"]["scores"]
