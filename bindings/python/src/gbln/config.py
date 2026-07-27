# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

"""
GBLN configuration for I/O operations.

Provides GblnConfig dataclass for controlling serialisation and I/O behaviour.
"""

from dataclasses import dataclass


@dataclass
class GblnConfig:
    """
    Configuration for GBLN I/O operations.

    Attributes:
        mini_mode: Use MINI GBLN format (no whitespace). Default: True
        compress: Enable XZ compression. Default: True
        compression_level: XZ compression level (0-9). Default: 6
        indent: Indentation width for pretty format. Default: 2
        strip_comments: Remove comments in I/O files. Default: True

    Example:
        >>> config = GblnConfig(compress=False)
        >>> write_io(data, 'output.gbln', config)
        # Creates output.io.gbln (no compression)

        >>> config = GblnConfig(mini_mode=False, indent=4)
        >>> write_io(data, 'formatted.gbln', config)
        # Creates formatted.io.gbln.xz with 4-space indentation
    """

    mini_mode: bool = True
    compress: bool = True
    compression_level: int = 6
    indent: int = 2
    strip_comments: bool = True

    def __post_init__(self) -> None:
        """Validate configuration values."""
        if not 0 <= self.compression_level <= 9:
            raise ValueError(
                f"compression_level must be 0-9, got {self.compression_level}"
            )
        if self.indent < 0:
            raise ValueError(f"indent must be >= 0, got {self.indent}")
