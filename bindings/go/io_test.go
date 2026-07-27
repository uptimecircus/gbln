// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln

import (
	"os"
	"path/filepath"
	"testing"
)

func TestReadIO(t *testing.T) {
	result, err := ReadIO("testdata/valid/simple.gbln")
	if err != nil {
		t.Fatalf("ReadIO failed: %v", err)
	}

	root := result.(map[string]any)
	user := root["user"].(map[string]any)

	if user["id"] != int64(12345) {
		t.Errorf("Expected id=12345, got %v", user["id"])
	}
	if user["name"] != "Alice" {
		t.Errorf("Expected name=Alice, got %v", user["name"])
	}
}

func TestReadIONested(t *testing.T) {
	result, err := ReadIO("testdata/valid/nested.gbln")
	if err != nil {
		t.Fatalf("ReadIO failed: %v", err)
	}

	root := result.(map[string]any)
	response := root["response"].(map[string]any)

	if response["status"] != int64(200) {
		t.Errorf("Expected status=200, got %v", response["status"])
	}

	data := response["data"].(map[string]any)
	user := data["user"].(map[string]any)
	profile := user["profile"].(map[string]any)

	if profile["city"] != "Berlin" {
		t.Errorf("Expected city=Berlin, got %v", profile["city"])
	}
}

func TestReadIOArray(t *testing.T) {
	result, err := ReadIO("testdata/valid/array.gbln")
	if err != nil {
		t.Fatalf("ReadIO failed: %v", err)
	}

	root := result.(map[string]any)
	users := root["users"].([]any)

	if len(users) != 3 {
		t.Fatalf("Expected 3 users, got %d", len(users))
	}

	user1 := users[0].(map[string]any)
	if user1["name"] != "Alice" {
		t.Errorf("Expected Alice, got %v", user1["name"])
	}
}

func TestReadIONotFound(t *testing.T) {
	_, err := ReadIO("testdata/nonexistent.gbln")
	if err == nil {
		t.Fatal("Expected error for nonexistent file, got nil")
	}

	ioErr, ok := err.(*IOError)
	if !ok {
		t.Fatalf("Expected *IOError, got %T", err)
	}

	if ioErr.Path != "testdata/nonexistent.gbln" {
		t.Errorf("Expected path in error, got: %s", ioErr.Path)
	}
}

func TestConfigValidation(t *testing.T) {
	tests := []struct {
		config      *Config
		shouldError bool
		description string
	}{
		{
			&Config{CompressionLevel: -1},
			true,
			"negative compression level",
		},
		{
			&Config{CompressionLevel: 10},
			true,
			"compression level too high",
		},
		{
			&Config{Indent: -1},
			true,
			"negative indent",
		},
		{
			&Config{CompressionLevel: 6, Indent: 2},
			false,
			"valid config",
		},
		{
			DefaultConfig,
			false,
			"default config",
		},
	}

	for _, tt := range tests {
		err := tt.config.Validate()
		if tt.shouldError && err == nil {
			t.Errorf("%s: expected error, got nil", tt.description)
		}
		if !tt.shouldError && err != nil {
			t.Errorf("%s: expected no error, got %v", tt.description, err)
		}
	}
}

func TestWriteIO(t *testing.T) {
	// WriteIO is now fully implemented!
	tempFile := filepath.Join(t.TempDir(), "test.gbln")

	data := map[string]any{
		"user": map[string]any{
			"id":   int64(123),
			"name": "Alice",
		},
	}

	err := WriteIO(data, tempFile, nil)
	if err != nil {
		t.Fatalf("WriteIO failed: %v", err)
	}

	// Verify file was created
	if _, err := os.Stat(tempFile); os.IsNotExist(err) {
		t.Fatal("Output file was not created")
	}

	// Read it back
	result, err := ReadIO(tempFile)
	if err != nil {
		t.Fatalf("ReadIO failed: %v", err)
	}

	root := result.(map[string]any)
	user := root["user"].(map[string]any)

	if user["id"] != int64(123) {
		t.Errorf("Expected id=123, got %v", user["id"])
	}
	if user["name"] != "Alice" {
		t.Errorf("Expected name=Alice, got %v", user["name"])
	}
}

func TestWriteIORoundtrip(t *testing.T) {
	tempFile := filepath.Join(t.TempDir(), "roundtrip.gbln")

	original := map[string]any{
		"response": map[string]any{
			"status": int64(200),
			"data": map[string]any{
				"items": []any{
					map[string]any{"id": int64(1), "name": "Item 1"},
					map[string]any{"id": int64(2), "name": "Item 2"},
				},
			},
		},
	}

	// Write
	err := WriteIO(original, tempFile, nil)
	if err != nil {
		t.Fatalf("WriteIO failed: %v", err)
	}

	// Read back
	result, err := ReadIO(tempFile)
	if err != nil {
		t.Fatalf("ReadIO failed: %v", err)
	}

	// Verify structure
	root := result.(map[string]any)
	response := root["response"].(map[string]any)

	if response["status"] != int64(200) {
		t.Errorf("status mismatch: got %v", response["status"])
	}

	data := response["data"].(map[string]any)
	items := data["items"].([]any)

	if len(items) != 2 {
		t.Fatalf("Expected 2 items, got %d", len(items))
	}

	item1 := items[0].(map[string]any)
	if item1["name"] != "Item 1" {
		t.Errorf("Item 1 name mismatch: got %v", item1["name"])
	}
}

func TestWriteValueIO(t *testing.T) {
	// Test internal writeValueIO with a parsed value
	// This works because we're using a managed GBLN value

	// First, parse a value
	val, err := ffiParse("user{id<u32>(123)name<s32>(Alice)}")
	if err != nil {
		t.Fatalf("ffiParse failed: %v", err)
	}

	// Write it to a temporary file
	tempFile := filepath.Join(t.TempDir(), "output.gbln")

	err = writeValueIO(val, tempFile, nil)
	if err != nil {
		t.Fatalf("writeValueIO failed: %v", err)
	}

	// Verify file was created
	if _, err := os.Stat(tempFile); os.IsNotExist(err) {
		t.Fatal("Output file was not created")
	}

	// Read it back
	result, err := ReadIO(tempFile)
	if err != nil {
		t.Fatalf("ReadIO failed: %v", err)
	}

	root := result.(map[string]any)
	user := root["user"].(map[string]any)

	if user["id"] != int64(123) {
		t.Errorf("Expected id=123, got %v", user["id"])
	}
	if user["name"] != "Alice" {
		t.Errorf("Expected name=Alice, got %v", user["name"])
	}
}

func TestWriteValueIOWithConfig(t *testing.T) {
	val, err := ffiParse("data{value<i32>(42)}")
	if err != nil {
		t.Fatalf("ffiParse failed: %v", err)
	}

	tempFile := filepath.Join(t.TempDir(), "output-compressed.gbln.xz")

	config := &Config{
		MiniMode:         true,
		Compress:         true,
		CompressionLevel: 9,
		Indent:           0,
		StripComments:    true,
	}

	err = writeValueIO(val, tempFile, config)
	if err != nil {
		t.Fatalf("writeValueIO with config failed: %v", err)
	}

	// Verify file was created
	if _, err := os.Stat(tempFile); os.IsNotExist(err) {
		t.Fatal("Output file was not created")
	}

	// Read it back (automatic decompression)
	result, err := ReadIO(tempFile)
	if err != nil {
		t.Fatalf("ReadIO failed: %v", err)
	}

	root := result.(map[string]any)
	data := root["data"].(map[string]any)

	if data["value"] != int64(42) {
		t.Errorf("Expected value=42, got %v", data["value"])
	}
}
