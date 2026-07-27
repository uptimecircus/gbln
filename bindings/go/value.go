// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln

/*
#include <stdlib.h>
*/
import "C"
import (
	"fmt"
	"reflect"
	"unsafe"
)

// valueToGo converts a GBLN value to a Go value.
//
// Returns map[string]any for objects, []any for arrays, or primitive values.
func valueToGo(v *value) (any, error) {
	if v == nil || v.ptr == nil {
		return nil, nil
	}

	valueType := ffiGetType(v)

	switch valueType {
	case valueTypeNull:
		return nil, nil

	case valueTypeBool:
		return ffiGetBool(v), nil

	case valueTypeI8, valueTypeI16, valueTypeI32, valueTypeI64:
		return ffiGetInt(v), nil

	case valueTypeU8, valueTypeU16, valueTypeU32, valueTypeU64:
		// Go's json.Unmarshal returns all numbers as float64 or int64
		// We convert unsigned to int64 for consistency
		return int64(ffiGetUint(v)), nil

	case valueTypeF32, valueTypeF64:
		return ffiGetFloat(v), nil

	case valueTypeStr:
		return ffiGetString(v), nil

	case valueTypeObject:
		return objectToGo(v)

	case valueTypeArray:
		return arrayToGo(v)

	default:
		return nil, &ParseError{Message: "unknown value type"}
	}
}

// objectToGo converts a GBLN object to a Go map.
func objectToGo(v *value) (map[string]any, error) {
	keys := ffiObjectKeys(v)
	result := make(map[string]any, len(keys))

	for _, key := range keys {
		val := ffiObjectGet(v, key)
		goVal, err := valueToGo(val)
		if err != nil {
			return nil, err
		}
		result[key] = goVal
	}

	return result, nil
}

// arrayToGo converts a GBLN array to a Go slice.
func arrayToGo(v *value) ([]any, error) {
	length := ffiArrayLen(v)
	result := make([]any, length)

	for i := 0; i < length; i++ {
		val := ffiArrayGet(v, i)
		goVal, err := valueToGo(val)
		if err != nil {
			return nil, err
		}
		result[i] = goVal
	}

	return result, nil
}

// goToValue converts a Go value to a GBLN value.
//
// Supports: int, int64, float64, string, bool, nil, map[string]any, []any
func goToValue(goVal any) (*value, error) {
	if goVal == nil {
		ptr := C.gbln_value_new_null()
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create null value"}
		}
		return newValue(ptr), nil
	}

	switch v := goVal.(type) {
	case bool:
		ptr := C.gbln_value_new_bool(C.bool(v))
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create bool value"}
		}
		return newValue(ptr), nil

	case int:
		return goIntToValue(int64(v))

	case int8:
		ptr := C.gbln_value_new_i8(C.int8_t(v))
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create i8 value"}
		}
		return newValue(ptr), nil

	case int16:
		ptr := C.gbln_value_new_i16(C.int16_t(v))
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create i16 value"}
		}
		return newValue(ptr), nil

	case int32:
		ptr := C.gbln_value_new_i32(C.int32_t(v))
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create i32 value"}
		}
		return newValue(ptr), nil

	case int64:
		return goIntToValue(v)

	case uint8:
		ptr := C.gbln_value_new_u8(C.uint8_t(v))
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create u8 value"}
		}
		return newValue(ptr), nil

	case uint16:
		ptr := C.gbln_value_new_u16(C.uint16_t(v))
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create u16 value"}
		}
		return newValue(ptr), nil

	case uint32:
		ptr := C.gbln_value_new_u32(C.uint32_t(v))
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create u32 value"}
		}
		return newValue(ptr), nil

	case uint64:
		ptr := C.gbln_value_new_u64(C.uint64_t(v))
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create u64 value"}
		}
		return newValue(ptr), nil

	case float32:
		ptr := C.gbln_value_new_f32(C.float(v))
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create f32 value"}
		}
		return newValue(ptr), nil

	case float64:
		ptr := C.gbln_value_new_f64(C.double(v))
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create f64 value"}
		}
		return newValue(ptr), nil

	case string:
		return goStringToValue(v)

	case map[string]any:
		return goMapToValue(v)

	case []any:
		return goSliceToValue(v)

	default:
		// Try to handle via reflection
		return goReflectToValue(goVal)
	}
}

// goIntToValue converts a Go int64 to smallest fitting GBLN integer type.
func goIntToValue(v int64) (*value, error) {
	// Choose smallest type that fits
	if v >= -128 && v <= 127 {
		ptr := C.gbln_value_new_i8(C.int8_t(v))
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create i8 value"}
		}
		return newValue(ptr), nil
	}
	if v >= -32768 && v <= 32767 {
		ptr := C.gbln_value_new_i16(C.int16_t(v))
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create i16 value"}
		}
		return newValue(ptr), nil
	}
	if v >= -2147483648 && v <= 2147483647 {
		ptr := C.gbln_value_new_i32(C.int32_t(v))
		if ptr == nil {
			return nil, &SerialiseError{Message: "failed to create i32 value"}
		}
		return newValue(ptr), nil
	}

	ptr := C.gbln_value_new_i64(C.int64_t(v))
	if ptr == nil {
		return nil, &SerialiseError{Message: "failed to create i64 value"}
	}
	return newValue(ptr), nil
}

// goStringToValue converts a Go string to GBLN string with auto-sized type.
func goStringToValue(v string) (*value, error) {
	charCount := len([]rune(v)) // UTF-8 character count

	// Choose appropriate string type
	var maxLen int
	if charCount <= 64 {
		maxLen = 64
	} else if charCount <= 256 {
		maxLen = 256
	} else if charCount <= 1024 {
		maxLen = 1024
	} else {
		return nil, &SerialiseError{
			Message: fmt.Sprintf("string too long: %d characters (max: 1024)", charCount),
		}
	}

	cStr := C.CString(v)
	defer C.free(unsafe.Pointer(cStr))

	ptr := C.gbln_value_new_str(cStr, C.size_t(maxLen))
	if ptr == nil {
		msg := ffiGetLastError()
		return nil, &SerialiseError{Message: msg}
	}

	return newValue(ptr), nil
}

// goMapToValue converts a Go map to GBLN object.
func goMapToValue(m map[string]any) (*value, error) {
	obj := ffiNewObject()
	if obj == nil {
		return nil, &SerialiseError{Message: "failed to create object"}
	}

	for key, val := range m {
		gblnVal, err := goToValue(val)
		if err != nil {
			return nil, err
		}

		if err := ffiObjectInsert(obj, key, gblnVal); err != nil {
			return nil, err
		}
	}

	return obj, nil
}

// goSliceToValue converts a Go slice to GBLN array.
func goSliceToValue(s []any) (*value, error) {
	arr := ffiNewArray()
	if arr == nil {
		return nil, &SerialiseError{Message: "failed to create array"}
	}

	for _, val := range s {
		gblnVal, err := goToValue(val)
		if err != nil {
			return nil, err
		}

		if err := ffiArrayPush(arr, gblnVal); err != nil {
			return nil, err
		}
	}

	return arr, nil
}

// goReflectToValue uses reflection to convert complex Go types.
func goReflectToValue(goVal any) (*value, error) {
	rv := reflect.ValueOf(goVal)

	switch rv.Kind() {
	case reflect.Slice, reflect.Array:
		// Convert to []any
		length := rv.Len()
		slice := make([]any, length)
		for i := 0; i < length; i++ {
			slice[i] = rv.Index(i).Interface()
		}
		return goSliceToValue(slice)

	case reflect.Map:
		// Convert to map[string]any
		if rv.Type().Key().Kind() != reflect.String {
			return nil, &SerialiseError{
				Message: "map key must be string",
			}
		}

		m := make(map[string]any)
		for _, key := range rv.MapKeys() {
			m[key.String()] = rv.MapIndex(key).Interface()
		}
		return goMapToValue(m)

	default:
		return nil, &SerialiseError{
			Message: fmt.Sprintf("unsupported type: %T", goVal),
		}
	}
}
