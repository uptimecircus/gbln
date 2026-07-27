# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""Tests for GBLN configuration."""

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
