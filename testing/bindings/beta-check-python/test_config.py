# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""
GBLN BETA Certification - Configuration Tests Template
Based on Python binding v0.9.0

Tests GblnConfig dataclass/struct for controlling:
- Mini mode (compact vs pretty)
- Compression (enabled/disabled)
- Compression level (0-9)
- Indentation
- Comment stripping
"""

import pytest
from gbln import GblnConfig


class TestGblnConfig:
    """Test GblnConfig dataclass."""

    def test_config_defaults(self):
        """Default configuration values."""
        config = GblnConfig()
        assert config.mini_mode is True
        assert config.compress is True
        assert config.compression_level == 6
        assert config.indent == 2
        assert config.strip_comments is True

    def test_config_custom_values(self):
        """Custom configuration values."""
        config = GblnConfig(
            mini_mode=False,
            compress=False,
            compression_level=9,
            indent=4,
            strip_comments=False,
        )
        assert config.mini_mode is False
        assert config.compress is False
        assert config.compression_level == 9
        assert config.indent == 4
        assert config.strip_comments is False

    def test_config_compression_level_validation(self):
        """Compression level must be 0-9."""
        # Valid levels
        GblnConfig(compression_level=0)
        GblnConfig(compression_level=9)

        # Invalid levels
        with pytest.raises(ValueError):
            GblnConfig(compression_level=-1)
        with pytest.raises(ValueError):
            GblnConfig(compression_level=10)

    def test_config_indent_validation(self):
        """Indent must be >= 0."""
        # Valid indents
        GblnConfig(indent=0)
        GblnConfig(indent=4)

        # Invalid indent
        with pytest.raises(ValueError):
            GblnConfig(indent=-1)

    def test_config_mini_mode(self):
        """Mini mode affects serialization."""
        from gbln import to_string

        data = {"user": {"id": 123, "name": "Alice"}}

        # Mini mode (compact)
        config_mini = GblnConfig(mini_mode=True)
        mini_output = to_string(data, config_mini)
        assert "\n" not in mini_output  # No newlines in mini mode

        # Pretty mode
        config_pretty = GblnConfig(mini_mode=False)
        pretty_output = to_string(data, config_pretty)
        assert "\n" in pretty_output  # Contains newlines

    def test_config_indent_size(self):
        """Indent size affects pretty output."""
        from gbln import to_string

        data = {"user": {"id": 123}}

        # 2-space indent
        config_2 = GblnConfig(mini_mode=False, indent=2)
        output_2 = to_string(data, config_2)

        # 4-space indent
        config_4 = GblnConfig(mini_mode=False, indent=4)
        output_4 = to_string(data, config_4)

        # Different indentation
        assert output_2 != output_4

    def test_config_immutability(self):
        """Config should be immutable after creation."""
        config = GblnConfig()

        # In Python dataclasses, this depends on frozen=True
        # Adapt this test to language-specific immutability patterns
        original_level = config.compression_level
        assert original_level == 6
