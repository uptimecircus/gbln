// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln

import (
	"strings"
	"testing"
)

func TestToStringSimple(t *testing.T) {
	data := map[string]any{
		"id":   int64(123),
		"name": "Alice",
	}

	result, err := ToString(data, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	// Check it contains both fields
	if !strings.Contains(result, "id") || !strings.Contains(result, "123") {
		t.Errorf("Result missing id field: %s", result)
	}
	if !strings.Contains(result, "name") || !strings.Contains(result, "Alice") {
		t.Errorf("Result missing name field: %s", result)
	}
}

func TestToStringPretty(t *testing.T) {
	data := map[string]any{
		"id":   int64(123),
		"name": "Alice",
	}

	result, err := ToStringPretty(data, 2)
	if err != nil {
		t.Fatalf("ToStringPretty failed: %v", err)
	}

	// Pretty format should have newlines
	if !strings.Contains(result, "\n") {
		t.Errorf("Pretty format should have newlines: %s", result)
	}
}

func TestToStringRoundtrip(t *testing.T) {
	original := map[string]any{
		"user": map[string]any{
			"id":       int64(12345),
			"name":     "Alice Johnson",
			"verified": true,
		},
	}

	// Go → GBLN string
	gblnStr, err := ToString(original, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	// GBLN string → Go
	parsed, err := Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	// Verify structure
	root := parsed.(map[string]any)
	user := root["user"].(map[string]any)

	if user["id"] != int64(12345) {
		t.Errorf("id mismatch: expected 12345, got %v", user["id"])
	}
	if user["name"] != "Alice Johnson" {
		t.Errorf("name mismatch: expected Alice Johnson, got %v", user["name"])
	}
	if user["verified"] != true {
		t.Errorf("verified mismatch: expected true, got %v", user["verified"])
	}
}

func TestToStringNestedStructure(t *testing.T) {
	data := map[string]any{
		"response": map[string]any{
			"status": int64(200),
			"data": map[string]any{
				"users": []any{
					map[string]any{"id": int64(1), "name": "Alice"},
					map[string]any{"id": int64(2), "name": "Bob"},
				},
			},
		},
	}

	gblnStr, err := ToString(data, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	// Parse back
	parsed, err := Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	// Navigate structure
	root := parsed.(map[string]any)
	response := root["response"].(map[string]any)
	responseData := response["data"].(map[string]any)
	users := responseData["users"].([]any)

	if len(users) != 2 {
		t.Errorf("Expected 2 users, got %d", len(users))
	}

	user1 := users[0].(map[string]any)
	if user1["name"] != "Alice" {
		t.Errorf("User 1 name mismatch: got %v", user1["name"])
	}
}

func TestToStringArray(t *testing.T) {
	data := map[string]any{
		"tags": []any{"rust", "python", "golang"},
	}

	gblnStr, err := ToString(data, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	// Parse back
	parsed, err := Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := parsed.(map[string]any)
	tags := root["tags"].([]any)

	expected := []string{"rust", "python", "golang"}
	if len(tags) != len(expected) {
		t.Fatalf("Expected %d tags, got %d", len(expected), len(tags))
	}

	for i, exp := range expected {
		if tags[i] != exp {
			t.Errorf("tags[%d]: expected %s, got %v", i, exp, tags[i])
		}
	}
}

func TestToStringAllTypes(t *testing.T) {
	data := map[string]any{
		"types": map[string]any{
			"int":    int64(42),
			"float":  float64(3.14),
			"string": "Hello GBLN",
			"bool":   true,
			"null":   nil,
		},
	}

	gblnStr, err := ToString(data, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	// Parse back
	parsed, err := Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := parsed.(map[string]any)
	types := root["types"].(map[string]any)

	if types["int"] != int64(42) {
		t.Errorf("int mismatch: got %v", types["int"])
	}
	if f, ok := types["float"].(float64); !ok || f < 3.13 || f > 3.15 {
		t.Errorf("float mismatch: got %v", types["float"])
	}
	if types["string"] != "Hello GBLN" {
		t.Errorf("string mismatch: got %v", types["string"])
	}
	if types["bool"] != true {
		t.Errorf("bool mismatch: got %v", types["bool"])
	}
	if types["null"] != nil {
		t.Errorf("null mismatch: got %v", types["null"])
	}
}

func TestToStringUTF8(t *testing.T) {
	data := map[string]any{
		"city":    "北京",
		"emoji":   "Hello👋",
		"german":  "Müller",
		"symbols": "€£¥",
	}

	gblnStr, err := ToString(data, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	// Parse back
	parsed, err := Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := parsed.(map[string]any)

	if root["city"] != "北京" {
		t.Errorf("city mismatch: got %v", root["city"])
	}
	if root["emoji"] != "Hello👋" {
		t.Errorf("emoji mismatch: got %v", root["emoji"])
	}
	if root["german"] != "Müller" {
		t.Errorf("german mismatch: got %v", root["german"])
	}
	if root["symbols"] != "€£¥" {
		t.Errorf("symbols mismatch: got %v", root["symbols"])
	}
}

func TestToStringEmptyStructures(t *testing.T) {
	data := map[string]any{
		"empty_obj":   map[string]any{},
		"empty_array": []any{},
	}

	gblnStr, err := ToString(data, true)
	if err != nil {
		t.Fatalf("ToString failed: %v", err)
	}

	// Parse back
	parsed, err := Parse(gblnStr)
	if err != nil {
		t.Fatalf("Parse failed: %v", err)
	}

	root := parsed.(map[string]any)

	emptyObj := root["empty_obj"].(map[string]any)
	if len(emptyObj) != 0 {
		t.Errorf("Expected empty object, got %d keys", len(emptyObj))
	}

	emptyArray := root["empty_array"].([]any)
	if len(emptyArray) != 0 {
		t.Errorf("Expected empty array, got %d elements", len(emptyArray))
	}
}
