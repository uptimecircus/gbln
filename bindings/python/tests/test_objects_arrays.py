# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

#!/usr/bin/env python3
"""
Comprehensive tests for object and array handling in Python bindings.

Tests cover:
- Object parsing (GBLN → Python)
- Array parsing (GBLN → Python)
- Object creation (Python → GBLN)
- Array creation (Python → GBLN)
- Round-trip conversions
- Nested structures
- Edge cases
"""

import os
import sys

# Add src to path
sys.path.insert(0, os.path.join(os.path.dirname(__file__), "..", "src"))

from gbln import parse, to_string, to_string_pretty


def test_parse_simple_object():
    """Test parsing simple objects."""
    print("Test: Parse simple object")

    gbln = "user{id<u32>(123)name<s64>(Alice)}"
    result = parse(gbln)

    assert isinstance(result, dict), "Result should be dict"
    assert "user" in result, "Should have 'user' key"
    assert result["user"]["id"] == 123, "ID should be 123"
    assert result["user"]["name"] == "Alice", "Name should be Alice"

    print("  ✓ Simple object parsing works")


def test_parse_nested_objects():
    """Test parsing nested objects."""
    print("Test: Parse nested objects")

    gbln = "response{status<u16>(200)data{user{id<u32>(456)name<s32>(Bob)}}}"
    result = parse(gbln)

    assert result["response"]["status"] == 200
    assert result["response"]["data"]["user"]["id"] == 456
    assert result["response"]["data"]["user"]["name"] == "Bob"

    print("  ✓ Nested object parsing works")


def test_parse_simple_array():
    """Test parsing simple arrays."""
    print("Test: Parse simple array")

    gbln = "tags<s16>[rust python golang]"
    result = parse(gbln)

    assert isinstance(result, dict), "Result should be dict"
    assert "tags" in result, "Should have 'tags' key"
    assert isinstance(result["tags"], list), "Value should be list"
    assert result["tags"] == ["rust", "python", "golang"]

    print("  ✓ Simple array parsing works")


def test_parse_object_array():
    """Test parsing arrays of objects."""
    print("Test: Parse object array")

    gbln = "users[{id<u32>(1)name<s32>(Alice)}{id<u32>(2)name<s32>(Bob)}]"
    result = parse(gbln)

    assert "users" in result
    assert isinstance(result["users"], list)
    assert len(result["users"]) == 2
    assert result["users"][0]["id"] == 1
    assert result["users"][0]["name"] == "Alice"
    assert result["users"][1]["id"] == 2
    assert result["users"][1]["name"] == "Bob"

    print("  ✓ Object array parsing works")


def test_create_simple_object():
    """Test creating objects from Python dicts."""
    print("Test: Create simple object")

    data = {"user": {"id": 789, "name": "Charlie", "active": True}}
    gbln = to_string(data)

    # Parse it back
    result = parse(gbln)

    assert result["user"]["id"] == 789
    assert result["user"]["name"] == "Charlie"
    assert result["user"]["active"] is True

    print(f"  GBLN: {gbln}")
    print("  ✓ Simple object creation works")


def test_create_nested_objects():
    """Test creating nested objects."""
    print("Test: Create nested objects")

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

    print(f"  GBLN: {gbln}")
    print("  ✓ Nested object creation works")


def test_create_simple_array():
    """Test creating arrays from Python lists."""
    print("Test: Create simple array")

    data = {"numbers": [1, 2, 3, 4, 5]}
    gbln = to_string(data)
    result = parse(gbln)

    assert result["numbers"] == [1, 2, 3, 4, 5]

    print(f"  GBLN: {gbln}")
    print("  ✓ Simple array creation works")


def test_create_object_array():
    """Test creating arrays of objects."""
    print("Test: Create object array")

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

    print(f"  GBLN (first 100 chars): {gbln[:100]}...")
    print("  ✓ Object array creation works")


def test_mixed_types():
    """Test objects with various types."""
    print("Test: Mixed types in object")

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

    print(f"  GBLN (first 150 chars): {gbln[:150]}...")
    print("  ✓ Mixed types work")


def test_empty_structures():
    """Test empty objects and arrays."""
    print("Test: Empty structures")

    # Empty object
    data1 = {"empty_obj": {}}
    gbln1 = to_string(data1)
    result1 = parse(gbln1)
    assert result1["empty_obj"] == {}

    # Empty array
    data2 = {"empty_arr": []}
    gbln2 = to_string(data2)
    result2 = parse(gbln2)
    assert result2["empty_arr"] == []

    print(f"  Empty object GBLN: {gbln1}")
    print(f"  Empty array GBLN: {gbln2}")
    print("  ✓ Empty structures work")


def test_pretty_printing():
    """Test pretty-printed output."""
    print("Test: Pretty printing")

    data = {
        "server": {
            "host": "localhost",
            "port": 8080,
            "endpoints": ["/api", "/health", "/metrics"],
        }
    }

    pretty = to_string_pretty(data)

    # Should contain newlines
    assert "\n" in pretty, "Pretty output should have newlines"

    # Should be parseable
    result = parse(pretty)
    assert result["server"]["port"] == 8080

    print("  Pretty output:")
    for line in pretty.split("\n")[:10]:  # First 10 lines
        print(f"    {line}")
    print("  ✓ Pretty printing works")


def test_round_trip_complex():
    """Test round-trip with complex nested structure."""
    print("Test: Complex round-trip")

    original = {
        "application": {
            "name": "GBLN Test",
            "version": "1.0.0",
            "features": {"parsing": True, "serialization": True, "validation": True},
            "supported_types": [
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
                "max_float": 1.7976931348623157e308,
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

    print(f"  GBLN size: {len(gbln)} bytes")
    print("  ✓ Complex round-trip works")


def test_unicode_strings():
    """Test Unicode string handling."""
    print("Test: Unicode strings")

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

    print("  ✓ Unicode strings work")


def run_all_tests():
    """Run all tests."""
    print("=" * 60)
    print("GBLN Python Bindings - Object & Array Tests")
    print("=" * 60)
    print()

    tests = [
        test_parse_simple_object,
        test_parse_nested_objects,
        test_parse_simple_array,
        test_parse_object_array,
        test_create_simple_object,
        test_create_nested_objects,
        test_create_simple_array,
        test_create_object_array,
        test_mixed_types,
        test_empty_structures,
        test_pretty_printing,
        test_round_trip_complex,
        test_unicode_strings,
    ]

    passed = 0
    failed = 0

    for test in tests:
        try:
            test()
            passed += 1
            print()
        except Exception as e:
            failed += 1
            print(f"  ✗ FAILED: {e}")
            import traceback

            traceback.print_exc()
            print()

    print("=" * 60)
    print(f"Results: {passed} passed, {failed} failed")
    print("=" * 60)

    return failed == 0


if __name__ == "__main__":
    success = run_all_tests()
    sys.exit(0 if success else 1)
