// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln

import "fmt"

// ParseError represents a parsing error with optional line/column information.
type ParseError struct {
	Message string
	Line    int
	Column  int
}

func (e *ParseError) Error() string {
	if e.Line > 0 {
		return fmt.Sprintf("parse error at line %d, column %d: %s",
			e.Line, e.Column, e.Message)
	}
	return fmt.Sprintf("parse error: %s", e.Message)
}

// ValidationError represents a validation error.
type ValidationError struct {
	Message string
	Field   string
}

func (e *ValidationError) Error() string {
	if e.Field != "" {
		return fmt.Sprintf("validation error in field %s: %s", e.Field, e.Message)
	}
	return fmt.Sprintf("validation error: %s", e.Message)
}

// IOError represents an I/O error.
type IOError struct {
	Message string
	Path    string
	Cause   error
}

func (e *IOError) Error() string {
	if e.Cause != nil {
		return fmt.Sprintf("I/O error (%s): %s: %v", e.Path, e.Message, e.Cause)
	}
	return fmt.Sprintf("I/O error (%s): %s", e.Path, e.Message)
}

func (e *IOError) Unwrap() error {
	return e.Cause
}

// SerialiseError represents a serialisation error.
type SerialiseError struct {
	Message string
	Value   string
}

func (e *SerialiseError) Error() string {
	if e.Value != "" {
		return fmt.Sprintf("serialise error for value %s: %s", e.Value, e.Message)
	}
	return fmt.Sprintf("serialise error: %s", e.Message)
}
