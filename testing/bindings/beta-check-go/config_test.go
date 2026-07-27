// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln_test

import (
	"testing"
	"github.com/gbln-org/gbln-go"
)

/**
 * GBLN BETA Certification - Configuration Tests Template (Go)
 * Based on Python binding v0.9.0
 * Adapted from Go binding config.go and io_test.go
 */

func TestConfigDefaults(t *testing.T) {
	config := gbln.DefaultConfig

	if !config.MiniMode {
		t.Error("Expected MiniMode=true")
	}
	if !config.Compress {
		t.Error("Expected Compress=true")
	}
	if config.CompressionLevel != 6 {
		t.Errorf("Expected CompressionLevel=6, got %d", config.CompressionLevel)
	}
	if config.Indent != 2 {
		t.Errorf("Expected Indent=2, got %d", config.Indent)
	}
	if !config.StripComments {
		t.Error("Expected StripComments=true")
	}
}

func TestConfigCustomValues(t *testing.T) {
	config := &gbln.Config{
		MiniMode:         false,
		Compress:         false,
		CompressionLevel: 9,
		Indent:           4,
		StripComments:    false,
	}

	if config.MiniMode {
		t.Error("Expected MiniMode=false")
	}
	if config.Compress {
		t.Error("Expected Compress=false")
	}
	if config.CompressionLevel != 9 {
		t.Errorf("Expected CompressionLevel=9, got %d", config.CompressionLevel)
	}
	if config.Indent != 4 {
		t.Errorf("Expected Indent=4, got %d", config.Indent)
	}
	if config.StripComments {
		t.Error("Expected StripComments=false")
	}
}

func TestConfigCompressionLevelValidMin(t *testing.T) {
	config := &gbln.Config{CompressionLevel: 0}
	err := config.Validate()
	if err != nil {
		t.Errorf("CompressionLevel=0 should be valid, got error: %v", err)
	}
}

func TestConfigCompressionLevelValidMax(t *testing.T) {
	config := &gbln.Config{CompressionLevel: 9}
	err := config.Validate()
	if err != nil {
		t.Errorf("CompressionLevel=9 should be valid, got error: %v", err)
	}
}

func TestConfigCompressionLevelInvalidNegative(t *testing.T) {
	config := &gbln.Config{CompressionLevel: -1}
	err := config.Validate()
	if err == nil {
		t.Error("CompressionLevel=-1 should be invalid")
	}
}

func TestConfigCompressionLevelInvalidTooHigh(t *testing.T) {
	config := &gbln.Config{CompressionLevel: 10}
	err := config.Validate()
	if err == nil {
		t.Error("CompressionLevel=10 should be invalid")
	}
}

func TestConfigIndentValidZero(t *testing.T) {
	config := &gbln.Config{Indent: 0}
	err := config.Validate()
	if err != nil {
		t.Errorf("Indent=0 should be valid, got error: %v", err)
	}
}

func TestConfigIndentValidPositive(t *testing.T) {
	config := &gbln.Config{Indent: 4}
	err := config.Validate()
	if err != nil {
		t.Errorf("Indent=4 should be valid, got error: %v", err)
	}
}

func TestConfigIndentInvalidNegative(t *testing.T) {
	config := &gbln.Config{Indent: -1}
	err := config.Validate()
	if err == nil {
		t.Error("Indent=-1 should be invalid")
	}
}

func TestConfigMiniModeAffectsSerialization(t *testing.T) {
	data := map[string]any{
		"id":   int64(123),
		"name": "Alice",
	}

	// Mini mode (compact)
	miniOutput, err := gbln.ToString(data, true)
	if err != nil {
		t.Fatalf("ToString with mini=true failed: %v", err)
	}

	// Check no newlines in mini mode
	for _, ch := range miniOutput {
		if ch == '\n' {
			t.Error("Mini mode output should not contain newlines")
			break
		}
	}

	// Pretty mode
	prettyOutput, err := gbln.ToStringPretty(data, 2)
	if err != nil {
		t.Fatalf("ToStringPretty failed: %v", err)
	}

	// Check for newlines in pretty mode
	hasNewline := false
	for _, ch := range prettyOutput {
		if ch == '\n' {
			hasNewline = true
			break
		}
	}
	if !hasNewline {
		t.Error("Pretty mode output should contain newlines")
	}
}

func TestConfigIndentSizeAffectsOutput(t *testing.T) {
	data := map[string]any{"id": int64(123)}

	// 2-space indent
	output2, err := gbln.ToStringPretty(data, 2)
	if err != nil {
		t.Fatalf("ToStringPretty with indent=2 failed: %v", err)
	}

	// 4-space indent
	output4, err := gbln.ToStringPretty(data, 4)
	if err != nil {
		t.Fatalf("ToStringPretty with indent=4 failed: %v", err)
	}

	// Different indentation should produce different output
	if output2 == output4 {
		t.Error("Different indent sizes should produce different output")
	}
}

func TestConfigStructImmutable(t *testing.T) {
	// Go structs are value types (copy-on-modify)
	config1 := gbln.Config{MiniMode: true}
	config2 := config1
	config2.MiniMode = false

	// config1 should be unchanged
	if !config1.MiniMode {
		t.Error("config1.MiniMode should still be true")
	}
	if config2.MiniMode {
		t.Error("config2.MiniMode should be false")
	}
}
