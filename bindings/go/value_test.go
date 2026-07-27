// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln

import (
	"testing"
)

func TestValueConversionInteger(t *testing.T) {
	tests := []struct {
		input    string
		expected int64
	}{
		{"value<i8>(127)", 127},
		{"value<i8>(-128)", -128},
		{"value<i16>(32000)", 32000},
		{"value<i32>(2000000)", 2000000},
		{"value<i64>(9000000000)", 9000000000},
		{"value<u8>(255)", 255},
		{"value<u16>(65000)", 65000},
		{"value<u32>(4000000)", 4000000},
	}

	for _, tt := range tests {
		result, err := Parse(tt.input)
		if err != nil {
			t.Fatalf("Parse(%q) failed: %v", tt.input, err)
		}

		root := result.(map[string]any)
		if root["value"] != tt.expected {
			t.Errorf("Parse(%q): expected %d, got %v", tt.input, tt.expected, root["value"])
		}
	}
}

func TestValueConversionFloat(t *testing.T) {
	tests := []struct {
		input    string
		expected float64
		delta    float64
	}{
		{"value<f32>(3.14)", 3.14, 0.01},
		{"value<f64>(2.718281828)", 2.718281828, 0.00001},
		{"value<f32>(-1.5)", -1.5, 0.01},
	}

	for _, tt := range tests {
		result, err := Parse(tt.input)
		if err != nil {
			t.Fatalf("Parse(%q) failed: %v", tt.input, err)
		}

		root := result.(map[string]any)
		val, ok := root["value"].(float64)
		if !ok {
			t.Fatalf("Parse(%q): expected float64, got %T", tt.input, root["value"])
		}

		if val < tt.expected-tt.delta || val > tt.expected+tt.delta {
			t.Errorf("Parse(%q): expected %f±%f, got %f", tt.input, tt.expected, tt.delta, val)
		}
	}
}

func TestValueConversionString(t *testing.T) {
	tests := []struct {
		input    string
		expected string
	}{
		{"value<s16>(Hello)", "Hello"},
		{"value<s32>(Hello World)", "Hello World"},
		{"value<s64>(A longer string with punctuation!)", "A longer string with punctuation!"},
		{"value<s128>()", ""},
	}

	for _, tt := range tests {
		result, err := Parse(tt.input)
		if err != nil {
			t.Fatalf("Parse(%q) failed: %v", tt.input, err)
		}

		root := result.(map[string]any)
		if root["value"] != tt.expected {
			t.Errorf("Parse(%q): expected %q, got %v", tt.input, tt.expected, root["value"])
		}
	}
}

func TestValueConversionUTF8(t *testing.T) {
	tests := []struct {
		input    string
		expected string
	}{
		{"city<s16>(北京)", "北京"},
		{"emoji<s32>(Hello👋)", "Hello👋"},
		{"german<s32>(Müller)", "Müller"},
		{"symbols<s32>(€£¥)", "€£¥"},
	}

	for _, tt := range tests {
		result, err := Parse(tt.input)
		if err != nil {
			t.Fatalf("Parse(%q) failed: %v", tt.input, err)
		}

		root := result.(map[string]any)
		if root[getKey(tt.input)] != tt.expected {
			t.Errorf("Parse(%q): expected %q, got %v", tt.input, tt.expected, root[getKey(tt.input)])
		}
	}
}

func getKey(input string) string {
	// Extract key from input like "key<type>(value)"
	for i, c := range input {
		if c == '<' {
			return input[:i]
		}
	}
	return ""
}

func TestValueConversionEmptyStructures(t *testing.T) {
	tests := []struct {
		input       string
		description string
	}{
		{"obj{}", "empty object"},
		{"arr[]", "empty array"},
	}

	for _, tt := range tests {
		result, err := Parse(tt.input)
		if err != nil {
			t.Fatalf("Parse(%q) failed: %v", tt.description, err)
		}

		root := result.(map[string]any)

		if tt.description == "empty object" {
			obj, ok := root["obj"].(map[string]any)
			if !ok {
				t.Fatalf("Expected map[string]any, got %T", root["obj"])
			}
			if len(obj) != 0 {
				t.Errorf("Expected empty object, got %d keys", len(obj))
			}
		} else {
			arr, ok := root["arr"].([]any)
			if !ok {
				t.Fatalf("Expected []any, got %T", root["arr"])
			}
			if len(arr) != 0 {
				t.Errorf("Expected empty array, got %d elements", len(arr))
			}
		}
	}
}

func TestValueConversionMixedArray(t *testing.T) {
	// Arrays with different types
	gblnStr := "mixed[<i32>(1)<s16>(two)<b>(t)<f32>(3.14)]"
	result, err := Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	mixed, ok := root["mixed"].([]any)
	if !ok {
		t.Fatalf("Expected []any, got %T", root["mixed"])
	}

	if len(mixed) != 4 {
		t.Fatalf("Expected 4 elements, got %d", len(mixed))
	}

	if mixed[0] != int64(1) {
		t.Errorf("mixed[0]: expected 1, got %v", mixed[0])
	}
	if mixed[1] != "two" {
		t.Errorf("mixed[1]: expected \"two\", got %v", mixed[1])
	}
	if mixed[2] != true {
		t.Errorf("mixed[2]: expected true, got %v", mixed[2])
	}
	if f, ok := mixed[3].(float64); !ok || f < 3.13 || f > 3.15 {
		t.Errorf("mixed[3]: expected ~3.14, got %v", mixed[3])
	}
}

func TestValueConversionNestedArrays(t *testing.T) {
	gblnStr := "matrix[[<i32>(1)<i32>(2)][<i32>(3)<i32>(4)]]"
	result, err := Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	matrix, ok := root["matrix"].([]any)
	if !ok {
		t.Fatalf("Expected []any, got %T", root["matrix"])
	}

	if len(matrix) != 2 {
		t.Fatalf("Expected 2 rows, got %d", len(matrix))
	}

	row1 := matrix[0].([]any)
	if len(row1) != 2 || row1[0] != int64(1) || row1[1] != int64(2) {
		t.Errorf("Row 1 mismatch: %+v", row1)
	}

	row2 := matrix[1].([]any)
	if len(row2) != 2 || row2[0] != int64(3) || row2[1] != int64(4) {
		t.Errorf("Row 2 mismatch: %+v", row2)
	}
}

func TestValueConversionDeeplyNested(t *testing.T) {
	gblnStr := "a{b{c{d{e<i32>(42)}}}}"
	result, err := Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	a := root["a"].(map[string]any)
	b := a["b"].(map[string]any)
	c := b["c"].(map[string]any)
	d := c["d"].(map[string]any)

	if d["e"] != int64(42) {
		t.Errorf("Expected e=42, got %v", d["e"])
	}
}
