// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln

import (
	"context"
)

// ReadIO reads a GBLN file with automatic XZ decompression.
//
// The function automatically detects XZ-compressed files and decompresses them.
//
// Example:
//
//	data, err := gbln.ReadIO("config.gbln.xz")
//	if err != nil {
//	    log.Fatal(err)
//	}
func ReadIO(path string) (any, error) {
	val, err := ffiReadIO(path)
	if err != nil {
		return nil, err
	}

	return valueToGo(val)
}

// WriteIO writes a Go value to a GBLN file with optional XZ compression.
//
// The config parameter controls formatting and compression.
// Pass nil to use DefaultConfig.
//
// Example:
//
//	user := map[string]any{
//	    "id":   123,
//	    "name": "Alice",
//	}
//
//	config := &gbln.Config{
//	    MiniMode: true,
//	    Compress: true,
//	    CompressionLevel: 6,
//	}
//
//	err := gbln.WriteIO(user, "user.gbln.xz", config)
func WriteIO(goValue any, path string, config *Config) error {
	// Convert Go value to GBLN value
	gblnVal, err := goToValue(goValue)
	if err != nil {
		return &IOError{
			Message: err.Error(),
			Path:    path,
			Cause:   err,
		}
	}

	// Write to file
	return writeValueIO(gblnVal, path, config)
}

// ReadIOContext reads a GBLN file with automatic XZ decompression and context support.
//
// Respects context cancellation during I/O operations.
//
// Example:
//
//	ctx, cancel := context.WithTimeout(context.Background(), 10*time.Second)
//	defer cancel()
//
//	data, err := gbln.ReadIOContext(ctx, "large-file.gbln.xz")
func ReadIOContext(ctx context.Context, path string) (any, error) {
	// Check context before starting
	if err := ctx.Err(); err != nil {
		return nil, err
	}

	// Read in goroutine to allow cancellation
	type result struct {
		value any
		err   error
	}

	resultChan := make(chan result, 1)

	go func() {
		val, err := ReadIO(path)
		resultChan <- result{value: val, err: err}
	}()

	select {
	case <-ctx.Done():
		return nil, ctx.Err()
	case res := <-resultChan:
		return res.value, res.err
	}
}

// WriteIOContext writes a Go value to a GBLN file with context support.
//
// Respects context cancellation during I/O operations.
//
// Example:
//
//	ctx, cancel := context.WithTimeout(context.Background(), 10*time.Second)
//	defer cancel()
//
//	err := gbln.WriteIOContext(ctx, data, "output.gbln.xz", nil)
func WriteIOContext(ctx context.Context, goValue any, path string, config *Config) error {
	// Check context before starting
	if err := ctx.Err(); err != nil {
		return err
	}

	// Write in goroutine to allow cancellation
	type result struct {
		err error
	}

	resultChan := make(chan result, 1)

	go func() {
		err := WriteIO(goValue, path, config)
		resultChan <- result{err: err}
	}()

	select {
	case <-ctx.Done():
		return ctx.Err()
	case res := <-resultChan:
		return res.err
	}
}

// writeValueIO is an internal helper that writes a managed GBLN value to file.
//
// This is used when we already have a parsed GBLN value.
func writeValueIO(v *value, path string, config *Config) error {
	if config != nil {
		if err := config.Validate(); err != nil {
			return err
		}
	}

	return ffiWriteIO(v, path, config)
}
