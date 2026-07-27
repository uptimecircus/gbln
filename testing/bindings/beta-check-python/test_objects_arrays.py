# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""
GBLN BETA Certification - Objects & Arrays Tests Template
Based on Python binding v0.9.0

Tests cover:
- Object parsing (GBLN → native)
- Array parsing (GBLN → native)
- Object creation (native → GBLN)
- Array creation (native → GBLN)
- Round-trip conversions
- Nested structures
- Edge cases
"""

import pytest
from gbln import parse, to_string, to_string_pretty


class TestParseObjects:
    """Test object parsing."""

    def test_parse_simple_object(self):
        """Parse simple object."""
        gbln = "user{id<u32>(123)name<s64>(Alice)}"
        result = parse(gbln)

        assert isinstance(result, dict)
        assert "user" in result
        assert result["user"]["id"] == 123
        assert result["user"]["name"] == "Alice"

    def test_parse_nested_objects(self):
        """Parse nested objects."""
        gbln = "response{status<u16>(200)data{user{id<u32>(456)name<s32>(Bob)}}}"
        result = parse(gbln)

        assert result["response"]["status"] == 200
        assert result["response"]["data"]["user"]["id"] == 456
        assert result["response"]["data"]["user"]["name"] == "Bob"

    def test_parse_empty_object(self):
        """Parse empty object."""
        gbln = "empty{}"
        result = parse(gbln)

        assert result["empty"] == {}


class TestParseArrays:
    """Test array parsing."""

    def test_parse_simple_array(self):
        """Parse simple typed array."""
        gbln = "tags<s16>[rust python golang]"
        result = parse(gbln)

        assert isinstance(result, dict)
        assert "tags" in result
        assert isinstance(result["tags"], list)
        assert result["tags"] == ["rust", "python", "golang"]

    def test_parse_object_array(self):
        """Parse array of objects."""
        gbln = "users[{id<u32>(1)name<s32>(Alice)}{id<u32>(2)name<s32>(Bob)}]"
        result = parse(gbln)

        assert "users" in result
        assert isinstance(result["users"], list)
        assert len(result["users"]) == 2
        assert result["users"][0]["id"] == 1
        assert result["users"][0]["name"] == "Alice"
        assert result["users"][1]["id"] == 2
        assert result["users"][1]["name"] == "Bob"

    def test_parse_empty_array(self):
        """Parse empty array."""
        gbln = "empty[]"
        result = parse(gbln)

        assert result["empty"] == []


class TestCreateObjects:
    """Test object creation from native types."""

    def test_create_simple_object(self):
        """Create simple object."""
        data = {"user": {"id": 789, "name": "Charlie", "active": True}}
        gbln = to_string(data)
        result = parse(gbln)

        assert result["user"]["id"] == 789
        assert result["user"]["name"] == "Charlie"
        assert result["user"]["active"] is True

    def test_create_nested_objects(self):
        """Create nested objects."""
        data = {
            "config": {
                "server": {"host": "localhost", "port": 8080, "ssl": False},
                "database": {"host": "db.example.com", "port": 5432},
            }
        }

        gbln = to_string(data)
        result = parse(gbln)

        assert result["config"]["server"]["host"] == "localhost"
        assert result["config"]["server"]["port"] == 8080
        assert result["config"]["server"]["ssl"] is False
        assert result["config"]["database"]["host"] == "db.example.com"
        assert result["config"]["database"]["port"] == 5432


class TestCreateArrays:
    """Test array creation from native types."""

    def test_create_simple_array(self):
        """Create simple array."""
        data = {"numbers": [1, 2, 3, 4, 5]}
        gbln = to_string(data)
        result = parse(gbln)

        assert result["numbers"] == [1, 2, 3, 4, 5]

    def test_create_object_array(self):
        """Create array of objects."""
        data = {
            "employees": [
                {"id": 1, "name": "Alice", "department": "Engineering"},
                {"id": 2, "name": "Bob", "department": "Sales"},
                {"id": 3, "name": "Charlie", "department": "Marketing"},
            ]
        }

        gbln = to_string(data)
        result = parse(gbln)

        assert len(result["employees"]) == 3
        assert result["employees"][0]["name"] == "Alice"
        assert result["employees"][1]["department"] == "Sales"
        assert result["employees"][2]["id"] == 3


class TestMixedTypes:
    """Test objects with various types."""

    def test_mixed_types(self):
        """Object with all primitive types."""
        data = {
            "mixed": {
                "int": 42,
                "float": 3.14,
                "string": "hello",
                "bool": True,
                "null": None,
                "array": [1, 2, 3],
                "object": {"nested": "value"},
            }
        }

        gbln = to_string(data)
        result = parse(gbln)

        assert result["mixed"]["int"] == 42
        assert abs(result["mixed"]["float"] - 3.14) < 0.01
        assert result["mixed"]["string"] == "hello"
        assert result["mixed"]["bool"] is True
        assert result["mixed"]["null"] is None
        assert result["mixed"]["array"] == [1, 2, 3]
        assert result["mixed"]["object"]["nested"] == "value"


class TestPrettyPrinting:
    """Test pretty-printed output."""

    def test_pretty_printing(self):
        """Pretty-printed output should be parseable."""
        data = {
            "server": {
                "host": "localhost",
                "port": 8080,
                "endpoints": ["/api", "/health", "/metrics"],
            }
        }

        pretty = to_string_pretty(data)

        # Should contain newlines
        assert "\n" in pretty

        # Should be parseable
        result = parse(pretty)
        assert result["server"]["port"] == 8080


class TestRoundTrip:
    """Test round-trip conversions."""

    def test_round_trip_complex(self):
        """Round-trip with complex nested structure."""
        original = {
            "application": {
                "name": "GBLN Test",
                "version": "1.0.0",
                "features": {"parsing": True, "serialization": True, "validation": True},
                "features": {
                    "parsing": True,
                    "serialization": True,
                    "validation": True,
                },
                    "int",
                    "float",
                    "string",
                    "bool",
                    "null",
                    "array",
                    "object",
                ],
                "limits": {
                    "max_string": 1024,
                    "max_int": 9223372036854775807,
                },
            }
        }

        # Convert to GBLN
        gbln = to_string(original)

        # Parse back
        result = parse(gbln)

        # Verify structure
        assert result["application"]["name"] == "GBLN Test"
        assert result["application"]["version"] == "1.0.0"
        assert result["application"]["features"]["parsing"] is True
        assert len(result["application"]["supported_types"]) == 7
        assert result["application"]["limits"]["max_string"] == 1024


class TestUnicode:
    """Test Unicode handling."""

    def test_unicode_strings(self):
        """Unicode strings in objects."""
        data = {
            "greetings": {
                "english": "Hello",
                "german": "Hallo",
                "japanese": "こんにちは",
                "emoji": "Hello 👋 World 🌍",
            }
        }

        gbln = to_string(data)
        result = parse(gbln)

        assert result["greetings"]["english"] == "Hello"
        assert result["greetings"]["german"] == "Hallo"
        assert result["greetings"]["japanese"] == "こんにちは"
        assert result["greetings"]["emoji"] == "Hello 👋 World 🌍"
