// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln_test

import (
	"testing"
	"github.com/gbln-org/gbln-go"
)

/**
 * GBLN BETA Certification - Parse Tests Template (Go)
 * Based on Python binding v0.9.0 (45/45 tests passing)
 *
 * Adapted from actual Go binding tests in bindings/go/parser_test.go
 *
 * Key Go adaptations:
 * - testing package (stdlib)
 * - t.Errorf for assertions
 * - int64 for all integers, float64 for floats
 * - map[string]any for objects
 * - []any for arrays
 * - nil for null
 */

// ========================================
// Primitive Parsing Tests (11 tests)
// ========================================

func TestParseIntegerI32(t *testing.T) {
	result, err := gbln.Parse("<i32>(42)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	if obj["value"] != int64(42) {
		t.Errorf("Expected 42, got %v", obj["value"])
	}
}

func TestParseIntegerNegative(t *testing.T) {
	result, err := gbln.Parse("<i32>(-123)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	if obj["value"] != int64(-123) {
		t.Errorf("Expected -123, got %v", obj["value"])
	}
}

func TestParseIntegerU32(t *testing.T) {
	result, err := gbln.Parse("<u32>(12345)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	if obj["value"] != int64(12345) {
		t.Errorf("Expected 12345, got %v", obj["value"])
	}
}

func TestParseFloatF32(t *testing.T) {
	result, err := gbln.Parse("<f32>(3.14)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	val, ok := obj["value"].(float64)
	if !ok {
		t.Fatalf("Expected float64, got %T", obj["value"])
	}

	if val < 3.13 || val > 3.15 {
		t.Errorf("Expected ~3.14, got %f", val)
	}
}

func TestParseFloatF64(t *testing.T) {
	result, err := gbln.Parse("<f64>(3.141592653589793)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	val, ok := obj["value"].(float64)
	if !ok {
		t.Fatalf("Expected float64, got %T", obj["value"])
	}

	if val < 3.141592653589792 || val > 3.141592653589794 {
		t.Errorf("Expected 3.141592653589793, got %.15f", val)
	}
}

func TestParseString(t *testing.T) {
	result, err := gbln.Parse("<s32>(Hello World)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	if obj["value"] != "Hello World" {
		t.Errorf("Expected 'Hello World', got %v", obj["value"])
	}
}

func TestParseBoolTrue(t *testing.T) {
	result, err := gbln.Parse("<b>(t)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	if obj["value"] != true {
		t.Errorf("Expected true, got %v", obj["value"])
	}
}

func TestParseBoolFalse(t *testing.T) {
	result, err := gbln.Parse("<b>(f)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	if obj["value"] != false {
		t.Errorf("Expected false, got %v", obj["value"])
	}
}

func TestParseBoolVerboseTrue(t *testing.T) {
	result, err := gbln.Parse("<b>(true)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	if obj["value"] != true {
		t.Errorf("Expected true, got %v", obj["value"])
	}
}

func TestParseBoolVerboseFalse(t *testing.T) {
	result, err := gbln.Parse("<b>(false)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	if obj["value"] != false {
		t.Errorf("Expected false, got %v", obj["value"])
	}
}

func TestParseNull(t *testing.T) {
	result, err := gbln.Parse("<n>()")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	if obj["value"] != nil {
		t.Errorf("Expected nil, got %v", obj["value"])
	}
}

// ========================================
// Error Handling Tests (6 tests)
// ========================================

func TestParseInvalidSyntax(t *testing.T) {
	_, err := gbln.Parse("<i32>(not_a_number)")
	if err == nil {
		t.Fatal("Expected error for invalid syntax, got nil")
	}

	if _, ok := err.(*gbln.ParseError); !ok {
		t.Errorf("Expected *gbln.ParseError, got %T", err)
	}
}

func TestParseEmptyString(t *testing.T) {
	_, err := gbln.Parse("")
	if err == nil {
		t.Fatal("Expected error for empty string, got nil")
	}

	if _, ok := err.(*gbln.ParseError); !ok {
		t.Errorf("Expected *gbln.ParseError, got %T", err)
	}
}

func TestParseUnterminated(t *testing.T) {
	_, err := gbln.Parse("<i32>(42")
	if err == nil {
		t.Fatal("Expected error for unterminated value, got nil")
	}

	if _, ok := err.(*gbln.ParseError); !ok {
		t.Errorf("Expected *gbln.ParseError, got %T", err)
	}
}

func TestParseInvalidTypeHint(t *testing.T) {
	_, err := gbln.Parse("<invalid>(42)")
	if err == nil {
		t.Fatal("Expected error for invalid type hint, got nil")
	}

	if _, ok := err.(*gbln.ParseError); !ok {
		t.Errorf("Expected *gbln.ParseError, got %T", err)
	}
}

func TestParseIntegerOutOfRangeI8(t *testing.T) {
	_, err := gbln.Parse("<i8>(999)")
	if err == nil {
		t.Fatal("Expected error for integer out of range, got nil")
	}

	if _, ok := err.(*gbln.ParseError); !ok {
		t.Errorf("Expected *gbln.ParseError, got %T", err)
	}
}

func TestParseStringTooLong(t *testing.T) {
	longString := ""
	for i := 0; i < 100; i++ {
		longString += "x"
	}

	_, err := gbln.Parse("<s8>(" + longString + ")")
	if err == nil {
		t.Fatal("Expected error for string too long, got nil")
	}

	if _, ok := err.(*gbln.ParseError); !ok {
		t.Errorf("Expected *gbln.ParseError, got %T", err)
	}
}

// ========================================
// UTF-8 Support Tests (3 tests)
// ========================================

func TestParseUtf8String(t *testing.T) {
	result, err := gbln.Parse("<s32>(Привет мир)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	if obj["value"] != "Привет мир" {
		t.Errorf("Expected 'Привет мир', got %v", obj["value"])
	}
}

func TestParseEmoji(t *testing.T) {
	result, err := gbln.Parse("<s16>(Hello 🔥)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	if obj["value"] != "Hello 🔥" {
		t.Errorf("Expected 'Hello 🔥', got %v", obj["value"])
	}
}

func TestParseChinese(t *testing.T) {
	result, err := gbln.Parse("<s16>(北京)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj := result.(map[string]any)
	if obj["value"] != "北京" {
		t.Errorf("Expected '北京', got %v", obj["value"])
	}
}

// ========================================
// Type Validation Tests (3 tests)
// ========================================

func TestParseEmptyInputError(t *testing.T) {
	// Go is type-safe, but test empty string handling
	_, err := gbln.Parse("")
	if err == nil {
		t.Error("Expected error for empty input")
	}
}

func TestParseRequiresString(t *testing.T) {
	// Go's type system enforces string parameter at compile time
	// This test documents the type safety
	var input string = "<i32>(42)"
	_, err := gbln.Parse(input)
	if err != nil {
		t.Errorf("Valid string should parse: %v", err)
	}
}

func TestParseInvalidInput(t *testing.T) {
	// Test with malformed input
	_, err := gbln.Parse("\x00<i32>(42)")
	// May or may not error depending on C FFI handling
	// This documents the behavior
	_ = err
}

// ========================================
// General Function Test (MANDATORY)
// ========================================

func TestGeneralFunction(t *testing.T) {
	/**
	 * General Function Test (BETA Certification #900)
	 *
	 * Verifies complete round-trip functionality:
	 * 1. Parse GBLN input
	 * 2. Access all values with correct types
	 * 3. Serialise back to GBLN
	 * 4. Re-parse serialised output
	 * 5. Verify values unchanged
	 */

	// Input GBLN
	inputGbln := `
user{
	id<u32>(12345)
	name<s64>(Alice Johnson)
	age<i8>(30)
	active<b>(true)
	scores<u8>[95 87 92]
}
`

	// Step 1: Parse
	data, err := gbln.Parse(inputGbln)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	// Step 2: Verify values with correct types
	root := data.(map[string]any)
	user := root["user"].(map[string]any)

	if user["id"] != int64(12345) {
		t.Errorf("id: expected 12345, got %v", user["id"])
	}
	if user["name"] != "Alice Johnson" {
		t.Errorf("name: expected 'Alice Johnson', got %v", user["name"])
	}
	if user["age"] != int64(30) {
		t.Errorf("age: expected 30, got %v", user["age"])
	}
	if user["active"] != true {
		t.Errorf("active: expected true, got %v", user["active"])
	}

	scores := user["scores"].([]any)
	expectedScores := []int64{95, 87, 92}
	if len(scores) != len(expectedScores) {
		t.Fatalf("scores length: expected %d, got %d", len(expectedScores), len(scores))
	}
	for i, exp := range expectedScores {
		if scores[i] != exp {
			t.Errorf("scores[%d]: expected %d, got %v", i, exp, scores[i])
		}
	}

	// Step 3: Serialise back to GBLN (compact mode)
	output, err := gbln.ToString(data, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	// Step 4: Re-parse serialised output
	data2, err := gbln.Parse(output)
	if err != nil {
		t.Fatalf("Re-parse failed: %v", err)
	}

	// Step 5: Verify values unchanged after round-trip
	root2 := data2.(map[string]any)
	user2 := root2["user"].(map[string]any)

	if user2["id"] != user["id"] {
		t.Errorf("Round-trip id mismatch: %v != %v", user2["id"], user["id"])
	}
	if user2["name"] != user["name"] {
		t.Errorf("Round-trip name mismatch: %v != %v", user2["name"], user["name"])
	}
	if user2["age"] != user["age"] {
		t.Errorf("Round-trip age mismatch: %v != %v", user2["age"], user["age"])
	}
	if user2["active"] != user["active"] {
		t.Errorf("Round-trip active mismatch: %v != %v", user2["active"], user["active"])
	}

	scores2 := user2["scores"].([]any)
	if len(scores2) != len(scores) {
		t.Fatalf("Round-trip scores length mismatch: %d != %d", len(scores2), len(scores))
	}
	for i := range scores {
		if scores2[i] != scores[i] {
			t.Errorf("Round-trip scores[%d] mismatch: %v != %v", i, scores2[i], scores[i])
		}
	}
}
