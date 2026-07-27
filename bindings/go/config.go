// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln

// Config holds GBLN I/O configuration.
//
// All fields are optional with sensible defaults.
type Config struct {
	// Use MINI GBLN format (no whitespace)
	MiniMode bool

	// Enable XZ compression for I/O files
	Compress bool

	// XZ compression level (0-9)
	CompressionLevel int

	// Indentation width for pretty format
	Indent int

	// Remove comments in I/O files
	StripComments bool
}

// DefaultConfig provides sensible defaults for GBLN I/O operations.
var DefaultConfig = &Config{
	MiniMode:         true,
	Compress:         true,
	CompressionLevel: 6,
	Indent:           2,
	StripComments:    true,
}

// Validate checks if configuration is valid.
func (c *Config) Validate() error {
	if c.CompressionLevel < 0 || c.CompressionLevel > 9 {
		return &ValidationError{
			Message: "compression level must be 0-9",
			Field:   "CompressionLevel",
		}
	}

	if c.Indent < 0 {
		return &ValidationError{
			Message: "indent must be >= 0",
			Field:   "Indent",
		}
	}

	return nil
}
