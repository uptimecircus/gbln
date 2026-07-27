// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln_test

import (
	"testing"
	"github.com/gbln-org/gbln-go"
)

/**
 * GBLN BETA Certification - Objects & Arrays Tests Template (Go)
 * Based on Python binding v0.9.0
 * Adapted from Go binding parser_test.go
 */

// ========================================
// Object Parsing Tests (3 tests)
// ========================================

func TestParseSimpleObject(t *testing.T) {
	gblnStr := "user{id<u32>(123)name<s64>(Alice)}"
	result, err := gbln.Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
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

func TestParseNestedObjects(t *testing.T) {
	gblnStr := "response{status<u16>(200)data{user{id<u32>(456)name<s32>(Bob)}}}"
	result, err := gbln.Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	response := root["response"].(map[string]any)
	data := response["data"].(map[string]any)
	user := data["user"].(map[string]any)

	if response["status"] != int64(200) {
		t.Errorf("Expected status=200, got %v", response["status"])
	}
	if user["id"] != int64(456) {
		t.Errorf("Expected id=456, got %v", user["id"])
	}
	if user["name"] != "Bob" {
		t.Errorf("Expected name=Bob, got %v", user["name"])
	}
}

func TestParseEmptyObject(t *testing.T) {
	gblnStr := "empty{}"
	result, err := gbln.Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	empty := root["empty"].(map[string]any)

	if len(empty) != 0 {
		t.Errorf("Expected empty object, got %d keys", len(empty))
	}
}

// ========================================
// Array Parsing Tests (3 tests)
// ========================================

func TestParseSimpleArray(t *testing.T) {
	gblnStr := "tags<s16>[rust python golang]"
	result, err := gbln.Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	tags := root["tags"].([]any)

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
	result, err := gbln.Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	users := root["users"].([]any)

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

func TestParseEmptyArray(t *testing.T) {
	gblnStr := "empty[]"
	result, err := gbln.Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	empty := root["empty"].([]any)

	if len(empty) != 0 {
		t.Errorf("Expected empty array, got %d elements", len(empty))
	}
}

// ========================================
// Object Creation Tests (2 tests)
// ========================================

func TestCreateSimpleObject(t *testing.T) {
	data := map[string]any{
		"id":     int64(789),
		"name":   "Charlie",
		"active": true,
	}

	gblnStr, err := gbln.ToString(data, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	result, err := gbln.Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	if root["id"] != int64(789) {
		t.Errorf("Expected id=789, got %v", root["id"])
	}
	if root["name"] != "Charlie" {
		t.Errorf("Expected name=Charlie, got %v", root["name"])
	}
	if root["active"] != true {
		t.Errorf("Expected active=true, got %v", root["active"])
	}
}

func TestCreateNestedObjects(t *testing.T) {
	data := map[string]any{
		"server": map[string]any{
			"host": "localhost",
			"port": int64(8080),
			"ssl":  false,
		},
		"database": map[string]any{
			"host": "db.example.com",
			"port": int64(5432),
		},
	}

	gblnStr, err := gbln.ToString(data, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	result, err := gbln.Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	server := root["server"].(map[string]any)
	database := root["database"].(map[string]any)

	if server["host"] != "localhost" {
		t.Errorf("server.host mismatch")
	}
	if server["port"] != int64(8080) {
		t.Errorf("server.port mismatch")
	}
	if server["ssl"] != false {
		t.Errorf("server.ssl mismatch")
	}
	if database["host"] != "db.example.com" {
		t.Errorf("database.host mismatch")
	}
	if database["port"] != int64(5432) {
		t.Errorf("database.port mismatch")
	}
}

// ========================================
// Array Creation Tests (2 tests)
// ========================================

func TestCreateSimpleArray(t *testing.T) {
	data := map[string]any{
		"numbers": []any{int64(1), int64(2), int64(3), int64(4), int64(5)},
	}

	gblnStr, err := gbln.ToString(data, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	result, err := gbln.Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	numbers := root["numbers"].([]any)

	for i := 0; i < 5; i++ {
		if numbers[i] != int64(i+1) {
			t.Errorf("numbers[%d]: expected %d, got %v", i, i+1, numbers[i])
		}
	}
}

func TestCreateObjectArray(t *testing.T) {
	data := map[string]any{
		"employees": []any{
			map[string]any{"id": int64(1), "name": "Alice", "department": "Engineering"},
			map[string]any{"id": int64(2), "name": "Bob", "department": "Sales"},
			map[string]any{"id": int64(3), "name": "Charlie", "department": "Marketing"},
		},
	}

	gblnStr, err := gbln.ToString(data, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	result, err := gbln.Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	employees := root["employees"].([]any)

	if len(employees) != 3 {
		t.Fatalf("Expected 3 employees, got %d", len(employees))
	}

	emp1 := employees[0].(map[string]any)
	if emp1["name"] != "Alice" {
		t.Errorf("Employee 1 name mismatch")
	}

	emp2 := employees[1].(map[string]any)
	if emp2["department"] != "Sales" {
		t.Errorf("Employee 2 department mismatch")
	}

	emp3 := employees[2].(map[string]any)
	if emp3["id"] != int64(3) {
		t.Errorf("Employee 3 id mismatch")
	}
}

// ========================================
// Mixed Types Test (1 test)
// ========================================

func TestMixedTypes(t *testing.T) {
	data := map[string]any{
		"int":    int64(42),
		"float":  float64(3.14),
		"string": "hello",
		"bool":   true,
		"null":   nil,
		"array":  []any{int64(1), int64(2), int64(3)},
		"object": map[string]any{"nested": "value"},
	}

	gblnStr, err := gbln.ToString(data, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	result, err := gbln.Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)

	if root["int"] != int64(42) {
		t.Errorf("int mismatch")
	}
	if f, ok := root["float"].(float64); !ok || f < 3.13 || f > 3.15 {
		t.Errorf("float mismatch")
	}
	if root["string"] != "hello" {
		t.Errorf("string mismatch")
	}
	if root["bool"] != true {
		t.Errorf("bool mismatch")
	}
	if root["null"] != nil {
		t.Errorf("null mismatch")
	}

	array := root["array"].([]any)
	if len(array) != 3 {
		t.Errorf("array length mismatch")
	}

	object := root["object"].(map[string]any)
	if object["nested"] != "value" {
		t.Errorf("object nested value mismatch")
	}
}

// ========================================
// Pretty Printing Test (1 test)
// ========================================

func TestPrettyPrinting(t *testing.T) {
	data := map[string]any{
		"host":      "localhost",
		"port":      int64(8080),
		"endpoints": []any{"/api", "/health", "/metrics"},
	}

	pretty, err := gbln.ToStringPretty(data, 2)
	if err != nil {
		t.Fatalf("ToStringPretty failed: %v", err)
	}

	// Should contain newlines
	hasNewline := false
	for _, ch := range pretty {
		if ch == '\n' {
			hasNewline = true
			break
		}
	}
	if !hasNewline {
		t.Error("Pretty format should contain newlines")
	}

	// Should be parseable
	result, err := gbln.Parse(pretty)
	if err != nil {
		t.Fatalf("Parse of pretty output failed: %v", err)
	}

	root := result.(map[string]any)
	if root["port"] != int64(8080) {
		t.Errorf("Port mismatch after pretty round-trip")
	}
}

// ========================================
// Round-trip Test (1 test)
// ========================================

func TestRoundTripComplex(t *testing.T) {
	original := map[string]any{
		"name":    "GBLN Test",
		"version": "1.0.0",
		"features": map[string]any{
			"parsing":      true,
			"serialization": true,
			"validation":   true,
		},
		"supported_types": []any{"int", "float", "string", "bool", "null", "array", "object"},
		"limits": map[string]any{
			"max_string": int64(1024),
			"max_int":    int64(9223372036854775807),
		},
	}

	// Convert to GBLN
	gblnStr, err := gbln.ToString(original, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	// Parse back
	result, err := gbln.Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	// Verify structure
	root := result.(map[string]any)
	if root["name"] != "GBLN Test" {
		t.Errorf("name mismatch")
	}
	if root["version"] != "1.0.0" {
		t.Errorf("version mismatch")
	}

	features := root["features"].(map[string]any)
	if features["parsing"] != true {
		t.Errorf("features.parsing mismatch")
	}

	supportedTypes := root["supported_types"].([]any)
	if len(supportedTypes) != 7 {
		t.Errorf("Expected 7 supported types, got %d", len(supportedTypes))
	}

	limits := root["limits"].(map[string]any)
	if limits["max_string"] != int64(1024) {
		t.Errorf("limits.max_string mismatch")
	}
}

// ========================================
// Unicode Test (1 test)
// ========================================

func TestUnicodeStrings(t *testing.T) {
	data := map[string]any{
		"english":  "Hello",
		"german":   "Hallo",
		"japanese": "こんにちは",
		"emoji":    "Hello 👋 World 🌍",
	}

	gblnStr, err := gbln.ToString(data, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	result, err := gbln.Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := result.(map[string]any)
	if root["english"] != "Hello" {
		t.Errorf("english mismatch")
	}
	if root["german"] != "Hallo" {
		t.Errorf("german mismatch")
	}
	if root["japanese"] != "こんにちは" {
		t.Errorf("japanese mismatch")
	}
	if root["emoji"] != "Hello 👋 World 🌍" {
		t.Errorf("emoji mismatch")
	}
}
