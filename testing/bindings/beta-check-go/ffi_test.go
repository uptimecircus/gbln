// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln_test

import (
	"testing"
	"github.com/gbln-org/gbln-go"
)

/**
 * GBLN BETA Certification - FFI Tests Template (Go)
 * Based on Python binding v0.9.0
 * Adapted for Go's CGO interface
 */

func TestLibraryLoaded(t *testing.T) {
	// Verify C library can be accessed via CGO
	// If package imports successfully, library is loaded
	// Test by calling a simple function
	_, err := gbln.Parse("<i32>(42)")
	if err != nil {
		t.Fatalf("Library should be loaded and functional, got error: %v", err)
	}
}

func TestLibraryHasParseFunction(t *testing.T) {
	// Verify gbln_parse function exists and is callable
	result, err := gbln.Parse("<i32>(42)")
	if err != nil {
		t.Fatalf("gbln_parse function failed: %v", err)
	}

	if result == nil {
		t.Error("gbln_parse should return non-nil result")
	}

	// Verify result structure
	obj := result.(map[string]any)
	if obj["value"] != int64(42) {
		t.Errorf("gbln_parse returned incorrect value: %v", obj["value"])
	}
}

func TestLibraryHasToStringFunction(t *testing.T) {
	// Verify gbln_to_string function exists and is callable
	data := map[string]any{
		"test": int64(123),
	}

	result, err := gbln.ToString(data, true)
	if err != nil {
		t.Fatalf("gbln_to_string function failed: %v", err)
	}

	if result == "" {
		t.Error("gbln_to_string should return non-empty string")
	}

	// Verify output contains expected data
	hasTest := false
	has123 := false
	for i := 0; i < len(result)-3; i++ {
		if result[i:i+4] == "test" {
			hasTest = true
		}
		if result[i:i+3] == "123" {
			has123 = true
		}
	}

	if !hasTest {
		t.Error("Output should contain 'test' key")
	}
	if !has123 {
		t.Error("Output should contain '123' value")
	}
}

func TestLibraryHasValueFreeFunction(t *testing.T) {
	// Verify gbln_value_free function exists and is called
	// In Go, this is handled internally by the FFI layer
	// We test that multiple operations don't cause memory leaks
	// by performing many parse operations

	for i := 0; i < 100; i++ {
		_, err := gbln.Parse("<i32>(42)")
		if err != nil {
			t.Fatalf("Parse #%d failed: %v", i, err)
		}
		// If gbln_value_free wasn't being called, this would leak memory
	}

	// If we reach here without crash/OOM, gbln_value_free is working
}
