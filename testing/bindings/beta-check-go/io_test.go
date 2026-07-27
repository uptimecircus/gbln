// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln_test

import (
	"os"
	"path/filepath"
	"testing"
	"github.com/gbln-org/gbln-go"
)

/**
 * GBLN BETA Certification - I/O Tests Template (Go)
 * Based on Python binding v0.9.0
 * Adapted from Go binding io_test.go
 */

func TestWriteAndReadCompressed(t *testing.T) {
	tempDir := t.TempDir()
	testFile := filepath.Join(tempDir, "test.io.gbln.xz")

	original := map[string]any{
		"id":     int64(12345),
		"name":   "Alice",
		"active": true,
	}

	// Write with compression
	config := &gbln.Config{
		Compress:         true,
		CompressionLevel: 6,
	}

	err := gbln.WriteIO(original, testFile, config)
	if err != nil {
		t.Fatalf("WriteIO failed: %v", err)
	}

	// Verify file exists
	if _, err := os.Stat(testFile); os.IsNotExist(err) {
		t.Fatal("Output file was not created")
	}

	// Read back
	loaded, err := gbln.ReadIO(testFile)
	if err != nil {
		t.Fatalf("ReadIO failed: %v", err)
	}

	root := loaded.(map[string]any)
	if root["id"] != int64(12345) {
		t.Errorf("id mismatch: got %v", root["id"])
	}
	if root["name"] != "Alice" {
		t.Errorf("name mismatch: got %v", root["name"])
	}
	if root["active"] != true {
		t.Errorf("active mismatch: got %v", root["active"])
	}
}

func TestWriteAndReadUncompressed(t *testing.T) {
	tempDir := t.TempDir()
	testFile := filepath.Join(tempDir, "test.io.gbln")

	original := map[string]any{
		"id":   int64(999),
		"name": "Bob",
	}

	// Write without compression
	config := &gbln.Config{
		Compress: false,
	}

	err := gbln.WriteIO(original, testFile, config)
	if err != nil {
		t.Fatalf("WriteIO failed: %v", err)
	}

	// Verify file exists
	if _, err := os.Stat(testFile); os.IsNotExist(err) {
		t.Fatal("Output file was not created")
	}

	// Read back
	loaded, err := gbln.ReadIO(testFile)
	if err != nil {
		t.Fatalf("ReadIO failed: %v", err)
	}

	root := loaded.(map[string]any)
	if root["id"] != int64(999) {
		t.Errorf("id mismatch: got %v", root["id"])
	}
	if root["name"] != "Bob" {
		t.Errorf("name mismatch: got %v", root["name"])
	}
}

func TestCompressionReducesSize(t *testing.T) {
	tempDir := t.TempDir()
	compressedFile := filepath.Join(tempDir, "compressed.io.gbln.xz")
	uncompressedFile := filepath.Join(tempDir, "uncompressed.io.gbln")

	// Large data for noticeable compression
	users := make([]any, 100)
	for i := 0; i < 100; i++ {
		users[i] = map[string]any{
			"id":    int64(i),
			"name":  "User" + string(rune(i)),
			"email": "user" + string(rune(i)) + "@example.com",
		}
	}
	data := map[string]any{"users": users}

	// Write compressed
	configCompressed := &gbln.Config{
		Compress:         true,
		CompressionLevel: 9,
	}
	err := gbln.WriteIO(data, compressedFile, configCompressed)
	if err != nil {
		t.Fatalf("WriteIO compressed failed: %v", err)
	}

	// Write uncompressed
	configUncompressed := &gbln.Config{
		Compress: false,
	}
	err = gbln.WriteIO(data, uncompressedFile, configUncompressed)
	if err != nil {
		t.Fatalf("WriteIO uncompressed failed: %v", err)
	}

	// Compare sizes
	compressedInfo, err := os.Stat(compressedFile)
	if err != nil {
		t.Fatalf("Stat compressed file failed: %v", err)
	}

	uncompressedInfo, err := os.Stat(uncompressedFile)
	if err != nil {
		t.Fatalf("Stat uncompressed file failed: %v", err)
	}

	if compressedInfo.Size() >= uncompressedInfo.Size() {
		t.Errorf("Compressed file (%d bytes) should be smaller than uncompressed (%d bytes)",
			compressedInfo.Size(), uncompressedInfo.Size())
	}
}

func TestRoundTripComplexData(t *testing.T) {
	tempDir := t.TempDir()
	testFile := filepath.Join(tempDir, "complex.io.gbln.xz")

	original := map[string]any{
		"application": map[string]any{
			"name":    "Test App",
			"version": "1.0.0",
			"users": []any{
				map[string]any{"id": int64(1), "name": "Alice", "roles": []any{"admin", "user"}},
				map[string]any{"id": int64(2), "name": "Bob", "roles": []any{"user"}},
			},
			"config": map[string]any{
				"timeout": int64(30),
				"retries": int64(3),
				"debug":   false,
			},
		},
	}

	// Write
	err := gbln.WriteIO(original, testFile, nil)
	if err != nil {
		t.Fatalf("WriteIO failed: %v", err)
	}

	// Read
	loaded, err := gbln.ReadIO(testFile)
	if err != nil {
		t.Fatalf("ReadIO failed: %v", err)
	}

	// Verify structure
	root := loaded.(map[string]any)
	application := root["application"].(map[string]any)

	if application["name"] != "Test App" {
		t.Errorf("name mismatch")
	}
	if application["version"] != "1.0.0" {
		t.Errorf("version mismatch")
	}

	users := application["users"].([]any)
	if len(users) != 2 {
		t.Fatalf("Expected 2 users, got %d", len(users))
	}

	user1 := users[0].(map[string]any)
	if user1["name"] != "Alice" {
		t.Errorf("User 1 name mismatch")
	}

	config := application["config"].(map[string]any)
	if config["timeout"] != int64(30) {
		t.Errorf("timeout mismatch")
	}
}

func TestFileNotFound(t *testing.T) {
	tempDir := t.TempDir()
	nonExistent := filepath.Join(tempDir, "does_not_exist.io.gbln.xz")

	_, err := gbln.ReadIO(nonExistent)
	if err == nil {
		t.Fatal("Expected error for non-existent file, got nil")
	}

	if _, ok := err.(*gbln.IOError); !ok {
		t.Errorf("Expected *gbln.IOError, got %T", err)
	}
}

func TestInvalidCompressionLevel(t *testing.T) {
	tempDir := t.TempDir()
	testFile := filepath.Join(tempDir, "test.io.gbln.xz")

	data := map[string]any{"test": "data"}

	// Invalid compression level
	config := &gbln.Config{
		CompressionLevel: 99,
	}

	err := config.Validate()
	if err == nil {
		t.Error("CompressionLevel=99 should be invalid")
	}

	// Should not be able to write with invalid config
	// (if Validate() is called before WriteIO)
	if err != nil {
		// Expected validation error
		return
	}

	// If validation not enforced, WriteIO may fail
	err = gbln.WriteIO(data, testFile, config)
	if err == nil {
		t.Error("Expected error for invalid compression level")
	}
}
