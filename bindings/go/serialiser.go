// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln

// ToString serialises a Go value to GBLN string in MINI format (compact).
//
// The mini parameter controls formatting:
//   - true: MINI format (no whitespace, compact)
//   - false: Pretty format (with newlines and indentation)
//
// Example:
//
//	user := map[string]any{
//	    "id":   123,
//	    "name": "Alice",
//	}
//	gbln, err := gbln.ToString(user, true)
//	// Output: id<i8>(123)name<s64>(Alice)
func ToString(goValue any, mini bool) (string, error) {
	// Convert Go value to GBLN value
	gblnVal, err := goToValue(goValue)
	if err != nil {
		return "", err
	}

	// Serialise to string
	if mini {
		return ffiToString(gblnVal)
	}
	return ffiToStringPretty(gblnVal, 2)
}

// ToStringPretty serialises a Go value to GBLN string in pretty format.
//
// The indent parameter specifies the number of spaces per indentation level.
//
// Example:
//
//	user := map[string]any{
//	    "id":   123,
//	    "name": "Alice",
//	}
//	gbln, err := gbln.ToStringPretty(user, 2)
//	// Output:
//	// id<i8>(123)
//	// name<s64>(Alice)
func ToStringPretty(goValue any, indent int) (string, error) {
	// Convert Go value to GBLN value
	gblnVal, err := goToValue(goValue)
	if err != nil {
		return "", err
	}

	// Serialise to pretty string
	return ffiToStringPretty(gblnVal, indent)
}
