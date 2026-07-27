# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""
GBLN BETA Certification - I/O Tests Template
Based on Python binding v0.9.0

Tests for .io.gbln.xz file format (FS-enabled bindings only).
FS-disabled bindings (JavaScript) should SKIP these tests.

Tests:
- write_io() with compression
- read_io() with decompression
- Round-trip integrity
- Compression levels
"""

import os
import tempfile
from pathlib import Path

import pytest
from gbln import GblnConfig, parse, read_io, write_io


class TestIoOperations:
    """Test I/O operations with .io.gbln.xz format."""

    def setup_method(self):
        """Create temporary directory for test files."""
        self.temp_dir = tempfile.mkdtemp()

    def teardown_method(self):
        """Clean up temporary files."""
        import shutil

        shutil.rmtree(self.temp_dir, ignore_errors=True)

    def test_write_and_read_compressed(self):
        """Write and read compressed .io.gbln.xz file."""
        test_file = Path(self.temp_dir) / "test.io.gbln.xz"

        original = {"user": {"id": 12345, "name": "Alice", "active": True}}

        # Write with compression
        config = GblnConfig(compress=True, compression_level=6)
        write_io(original, test_file, config)

        assert test_file.exists()

        # Read back
        data = read_io(test_file)

        assert data["user"]["id"] == 12345
        assert data["user"]["name"] == "Alice"
        assert data["user"]["active"] is True

    def test_write_and_read_uncompressed(self):
        """Write and read uncompressed .io.gbln file."""
        test_file = Path(self.temp_dir) / "test.io.gbln"

        original = {"user": {"id": 999, "name": "Bob"}}

        # Write without compression
        config = GblnConfig(compress=False)
        write_io(original, test_file, config)

        assert test_file.exists()

        # Read back
        data = read_io(test_file)

        assert data["user"]["id"] == 999
        assert data["user"]["name"] == "Bob"

    def test_compression_reduces_size(self):
        """Compressed file should be smaller than uncompressed."""
        compressed_file = Path(self.temp_dir) / "compressed.io.gbln.xz"
        uncompressed_file = Path(self.temp_dir) / "uncompressed.io.gbln"

        # Large data for noticeable compression
        data = {
            "users": [
                {"id": i, "name": f"User{i}", "email": f"user{i}@example.com"}
                for i in range(100)
            ]
        }

        # Write compressed
        config_compressed = GblnConfig(compress=True, compression_level=9)
        write_io(data, compressed_file, config_compressed)

        # Write uncompressed
        config_uncompressed = GblnConfig(compress=False)
        write_io(data, uncompressed_file, config_uncompressed)

        compressed_size = compressed_file.stat().st_size
        uncompressed_size = uncompressed_file.stat().st_size

        assert compressed_size < uncompressed_size

    def test_round_trip_complex_data(self):
        """Round-trip with complex nested structure."""
        test_file = Path(self.temp_dir) / "complex.io.gbln.xz"

        original = {
            "application": {
                "name": "Test App",
                "version": "1.0.0",
                "users": [
                    {"id": 1, "name": "Alice", "roles": ["admin", "user"]},
                    {"id": 2, "name": "Bob", "roles": ["user"]},
                ],
                "config": {
                    "timeout": 30,
                    "retries": 3,
                    "debug": False,
                },
            }
        }

        # Write
        write_io(original, test_file)

        # Read
        data = read_io(test_file)

        # Verify structure
        assert data["application"]["name"] == "Test App"
        assert len(data["application"]["users"]) == 2
        assert data["application"]["users"][0]["name"] == "Alice"
        assert data["application"]["config"]["timeout"] == 30

    def test_file_not_found(self):
        """Reading non-existent file raises error."""
        non_existent = Path(self.temp_dir) / "does_not_exist.io.gbln.xz"

        with pytest.raises(FileNotFoundError):
            read_io(non_existent)

    def test_invalid_compression_level(self):
        """Invalid compression level raises ValueError."""
        test_file = Path(self.temp_dir) / "test.io.gbln.xz"
        data = {"test": "data"}

        with pytest.raises(ValueError):
            config = GblnConfig(compression_level=99)
            write_io(data, test_file, config)
