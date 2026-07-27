// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln

import (
	"context"
	"os"
)

// Parse parses a GBLN string to a Go value.
//
// Returns map[string]any for objects, []any for arrays, or primitive values.
//
// Example:
//
//	data, err := gbln.Parse("user{id<u32>(123)name<s32>(Alice)}")
//	if err != nil {
//	    log.Fatal(err)
//	}
//	user := data.(map[string]any)
//	fmt.Println(user["name"])  // "Alice"
func Parse(gblnString string) (any, error) {
	val, err := ffiParse(gblnString)
	if err != nil {
		return nil, err
	}

	return valueToGo(val)
}

// ParseFile parses a GBLN file to a Go value.
//
// Example:
//
//	config, err := gbln.ParseFile("config.gbln")
//	if err != nil {
//	    log.Fatal(err)
//	}
func ParseFile(path string) (any, error) {
	content, err := os.ReadFile(path)
	if err != nil {
		return nil, &IOError{
			Message: "failed to read file",
			Path:    path,
			Cause:   err,
		}
	}

	return Parse(string(content))
}

// ParseContext parses a GBLN string with cancellation support.
//
// Respects context cancellation during parsing.
//
// Example:
//
//	ctx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
//	defer cancel()
//
//	data, err := gbln.ParseContext(ctx, gblnString)
func ParseContext(ctx context.Context, gblnString string) (any, error) {
	// Check context before starting
	if err := ctx.Err(); err != nil {
		return nil, err
	}

	// Parse in goroutine to allow cancellation
	type result struct {
		value any
		err   error
	}

	resultChan := make(chan result, 1)

	go func() {
		val, err := Parse(gblnString)
		resultChan <- result{value: val, err: err}
	}()

	select {
	case <-ctx.Done():
		return nil, ctx.Err()
	case res := <-resultChan:
		return res.value, res.err
	}
}
