// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln

import (
	"os"
	"testing"
)

func TestParseSimpleInteger(t *testing.T) {
	result, err := Parse("value<i32>(42)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj, ok := result.(map[string]any)
	if !ok {
		t.Fatalf("Expected map[string]any, got %T", result)
	}

	if obj["value"] != int64(42) {
		t.Errorf("Expected 42, got %v", obj["value"])
	}
}

func TestParseSimpleString(t *testing.T) {
	result, err := Parse("name<s32>(Alice)")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	obj, ok := result.(map[string]any)
	if !ok {
		t.Fatalf("Expected map[string]any, got %T", result)
	}

	if obj["name"] != "Alice" {
		t.Errorf("Expected Alice, got %v", obj["name"])
	}
}

func TestParseBoolean(t *testing.T) {
	tests := []struct {
		input    string
		expected bool
	}{
		{"flag<b>(t)", true},
		{"flag<b>(true)", true},
		{"flag<b>(f)", false},
		{"flag<b>(false)", false},
	}

	for _, tt := range tests {
		result, err := Parse(tt.input)
		if err != nil {
			t.Fatalf("Parse(%q) failed: %v", tt.input, err)
		}

		obj := result.(map[string]any)
		if obj["flag"] != tt.expected {
			t.Errorf("Parse(%q): expected %v, got %v", tt.input, tt.expected, obj["flag"])
		}
	}
}

func TestParseObject(t *testing.T) {
	gblnStr := "user{id<u32>(12345)name<s64>(Alice)age<i8>(25)active<b>(t)}"
	result, err := Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root, ok := result.(map[string]any)
	if !ok {
		t.Fatalf("Expected map[string]any, got %T", result)
	}

	user, ok := root["user"].(map[string]any)
	if !ok {
		t.Fatalf("Expected user to be map[string]any, got %T", root["user"])
	}

	if user["id"] != int64(12345) {
		t.Errorf("Expected id=12345, got %v", user["id"])
	}
	if user["name"] != "Alice" {
		t.Errorf("Expected name=Alice, got %v", user["name"])
	}
	if user["age"] != int64(25) {
		t.Errorf("Expected age=25, got %v", user["age"])
	}
	if user["active"] != true {
		t.Errorf("Expected active=true, got %v", user["active"])
	}
}

func TestParseNestedObject(t *testing.T) {
	gblnStr := "response{status<u16>(200)data{user{id<u32>(123)name<s32>(Alice)}}}"
	result, err := Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	response := root["response"].(map[string]any)

	if response["status"] != int64(200) {
		t.Errorf("Expected status=200, got %v", response["status"])
	}

	data := response["data"].(map[string]any)
	user := data["user"].(map[string]any)

	if user["id"] != int64(123) {
		t.Errorf("Expected id=123, got %v", user["id"])
	}
	if user["name"] != "Alice" {
		t.Errorf("Expected name=Alice, got %v", user["name"])
	}
}

func TestParseArray(t *testing.T) {
	gblnStr := "tags<s16>[rust python golang]"
	result, err := Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	tags, ok := root["tags"].([]any)
	if !ok {
		t.Fatalf("Expected []any, got %T", root["tags"])
	}

	expected := []string{"rust", "python", "golang"}
	if len(tags) != len(expected) {
		t.Fatalf("Expected %d elements, got %d", len(expected), len(tags))
	}

	for i, exp := range expected {
		if tags[i] != exp {
			t.Errorf("tags[%d]: expected %s, got %v", i, exp, tags[i])
		}
	}
}

func TestParseObjectArray(t *testing.T) {
	gblnStr := "users[{id<u32>(1)name<s32>(Alice)}{id<u32>(2)name<s32>(Bob)}]"
	result, err := Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	users, ok := root["users"].([]any)
	if !ok {
		t.Fatalf("Expected []any, got %T", root["users"])
	}

	if len(users) != 2 {
		t.Fatalf("Expected 2 users, got %d", len(users))
	}

	user1 := users[0].(map[string]any)
	if user1["id"] != int64(1) || user1["name"] != "Alice" {
		t.Errorf("User 1 mismatch: %+v", user1)
	}

	user2 := users[1].(map[string]any)
	if user2["id"] != int64(2) || user2["name"] != "Bob" {
		t.Errorf("User 2 mismatch: %+v", user2)
	}
}

func TestParseFile(t *testing.T) {
	result, err := ParseFile("testdata/valid/simple.gbln")
	if err != nil {
		t.Fatalf("ParseFile failed: %v", err)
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

func TestParseFileNotFound(t *testing.T) {
	_, err := ParseFile("testdata/nonexistent.gbln")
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

func TestParseInvalidSyntax(t *testing.T) {
	content, err := os.ReadFile("testdata/invalid/bad-syntax.gbln")
	if err != nil {
		t.Fatalf("Failed to read test file: %v", err)
	}

	_, err = Parse(string(content))
	if err == nil {
		t.Fatal("Expected parse error for invalid syntax, got nil")
	}

	parseErr, ok := err.(*ParseError)
	if !ok {
		t.Fatalf("Expected *ParseError, got %T", err)
	}

	if parseErr.Message == "" {
		t.Error("Expected error message, got empty string")
	}
}

func TestParseNull(t *testing.T) {
	result, err := Parse("value<n>()")
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	if root["value"] != nil {
		t.Errorf("Expected nil, got %v", root["value"])
	}
}

func TestParseAllTypes(t *testing.T) {
	result, err := ParseFile("testdata/valid/types.gbln")
	if err != nil {
		t.Fatalf("ParseFile failed: %v", err)
	}

	root := result.(map[string]any)
	types := root["types"].(map[string]any)

	// Check integers
	if types["int8"] != int64(-127) {
		t.Errorf("int8: expected -127, got %v", types["int8"])
	}
	if types["uint8"] != int64(255) {
		t.Errorf("uint8: expected 255, got %v", types["uint8"])
	}

	// Check floats
	if f32, ok := types["float32"].(float64); !ok || f32 < 3.14 || f32 > 3.15 {
		t.Errorf("float32: expected ~3.14159, got %v", types["float32"])
	}

	// Check strings
	if types["short"] != "Hello" {
		t.Errorf("short: expected Hello, got %v", types["short"])
	}

	// Check booleans
	if types["flag"] != true {
		t.Errorf("flag: expected true, got %v", types["flag"])
	}
	if types["disabled"] != false {
		t.Errorf("disabled: expected false, got %v", types["disabled"])
	}

	// Check null
	if types["optional"] != nil {
		t.Errorf("optional: expected nil, got %v", types["optional"])
	}
}
