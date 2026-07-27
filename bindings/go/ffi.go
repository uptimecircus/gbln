// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package gbln

/*
#cgo linux,amd64 LDFLAGS: -L${SRCDIR}/../../core/ffi/libs/linux-x64 -lgbln
#cgo linux,arm64 LDFLAGS: -L${SRCDIR}/../../core/ffi/libs/linux-arm64 -lgbln
#cgo darwin,arm64 LDFLAGS: -L${SRCDIR}/../../core/ffi/libs/macos-arm64 -lgbln
#cgo windows,amd64 LDFLAGS: -L${SRCDIR}/../../core/ffi/libs/windows-x64 -lgbln
#cgo freebsd,amd64 LDFLAGS: -L${SRCDIR}/../../core/ffi/libs/freebsd-x64 -lgbln
#cgo freebsd,arm64 LDFLAGS: -L${SRCDIR}/../../core/ffi/libs/freebsd-arm64 -lgbln
#cgo android,arm64 LDFLAGS: -L${SRCDIR}/../../core/ffi/libs/android-arm64 -lgbln
#cgo android,amd64 LDFLAGS: -L${SRCDIR}/../../core/ffi/libs/android-x64 -lgbln

#include <stdlib.h>
#include <stdint.h>
#include <stdbool.h>

// Opaque types
typedef struct GblnValue GblnValue;
typedef struct GblnConfig GblnConfig;

// Error codes
typedef enum {
    GBLN_OK = 0,
    GBLN_ERROR_PARSE = 1,
    GBLN_ERROR_VALIDATION = 2,
    GBLN_ERROR_IO = 3,
    GBLN_ERROR_SERIALISE = 4,
    GBLN_ERROR_NULL_POINTER = 5,
    GBLN_ERROR_OUT_OF_MEMORY = 6,
} GblnErrorCode;

// Value types
typedef enum {
    GBLN_TYPE_NULL = 0,
    GBLN_TYPE_BOOL = 1,
    GBLN_TYPE_I8 = 2,
    GBLN_TYPE_I16 = 3,
    GBLN_TYPE_I32 = 4,
    GBLN_TYPE_I64 = 5,
    GBLN_TYPE_U8 = 6,
    GBLN_TYPE_U16 = 7,
    GBLN_TYPE_U32 = 8,
    GBLN_TYPE_U64 = 9,
    GBLN_TYPE_F32 = 10,
    GBLN_TYPE_F64 = 11,
    GBLN_TYPE_STR = 12,
    GBLN_TYPE_OBJECT = 13,
    GBLN_TYPE_ARRAY = 14,
} GblnValueType;

// Core functions
GblnErrorCode gbln_parse(const char* input, GblnValue** out_value);
GblnErrorCode gbln_to_string(const GblnValue* value, char** out_string);
GblnErrorCode gbln_to_string_pretty(const GblnValue* value, size_t indent, char** out_string);

// Memory management
void gbln_value_free(GblnValue* value);
void gbln_string_free(char* str);
void gbln_keys_free(char** keys);

// Type introspection
GblnValueType gbln_value_type(const GblnValue* value);

// Value extraction
int64_t gbln_value_as_i64(const GblnValue* value);
uint64_t gbln_value_as_u64(const GblnValue* value);
double gbln_value_as_f64(const GblnValue* value);
const char* gbln_value_as_str(const GblnValue* value);
bool gbln_value_as_bool(const GblnValue* value);

// Object operations
size_t gbln_object_len(const GblnValue* value);
char** gbln_object_keys(const GblnValue* value, size_t* out_count);
GblnValue* gbln_object_get(const GblnValue* value, const char* key);

// Array operations
size_t gbln_array_len(const GblnValue* value);
GblnValue* gbln_array_get(const GblnValue* value, size_t index);

// I/O operations
GblnErrorCode gbln_read_io(const char* path, GblnValue** out_value);
GblnErrorCode gbln_write_io(const GblnValue* value, const char* path, const GblnConfig* config);

// Configuration
GblnConfig* gbln_config_new(bool mini_mode, bool compress, int compression_level, size_t indent, bool strip_comments);
GblnConfig* gbln_config_new_io(void);
void gbln_config_free(GblnConfig* config);

// Error handling
const char* gbln_last_error_message(void);

// Value constructors - Integers
GblnValue* gbln_value_new_i8(int8_t value);
GblnValue* gbln_value_new_i16(int16_t value);
GblnValue* gbln_value_new_i32(int32_t value);
GblnValue* gbln_value_new_i64(int64_t value);
GblnValue* gbln_value_new_u8(uint8_t value);
GblnValue* gbln_value_new_u16(uint16_t value);
GblnValue* gbln_value_new_u32(uint32_t value);
GblnValue* gbln_value_new_u64(uint64_t value);

// Value constructors - Floats
GblnValue* gbln_value_new_f32(float value);
GblnValue* gbln_value_new_f64(double value);

// Value constructors - String, Bool, Null
GblnValue* gbln_value_new_str(const char* value, size_t max_len);
GblnValue* gbln_value_new_bool(bool value);
GblnValue* gbln_value_new_null(void);

// Object/Array building
GblnValue* gbln_value_new_object(void);
GblnErrorCode gbln_object_insert(GblnValue* object, const char* key, GblnValue* value);
GblnValue* gbln_value_new_array(void);
GblnErrorCode gbln_array_push(GblnValue* array, GblnValue* value);
*/
import "C"
import (
	"runtime"
	"unsafe"
)

// Value types from C FFI
const (
	valueTypeNull   = C.GBLN_TYPE_NULL
	valueTypeBool   = C.GBLN_TYPE_BOOL
	valueTypeI8     = C.GBLN_TYPE_I8
	valueTypeI16    = C.GBLN_TYPE_I16
	valueTypeI32    = C.GBLN_TYPE_I32
	valueTypeI64    = C.GBLN_TYPE_I64
	valueTypeU8     = C.GBLN_TYPE_U8
	valueTypeU16    = C.GBLN_TYPE_U16
	valueTypeU32    = C.GBLN_TYPE_U32
	valueTypeU64    = C.GBLN_TYPE_U64
	valueTypeF32    = C.GBLN_TYPE_F32
	valueTypeF64    = C.GBLN_TYPE_F64
	valueTypeStr    = C.GBLN_TYPE_STR
	valueTypeObject = C.GBLN_TYPE_OBJECT
	valueTypeArray  = C.GBLN_TYPE_ARRAY
)

// Error codes from C FFI
const (
	errorCodeOK           = C.GBLN_OK
	errorCodeParse        = C.GBLN_ERROR_PARSE
	errorCodeValidation   = C.GBLN_ERROR_VALIDATION
	errorCodeIO           = C.GBLN_ERROR_IO
	errorCodeSerialise    = C.GBLN_ERROR_SERIALISE
	errorCodeNullPointer  = C.GBLN_ERROR_NULL_POINTER
	errorCodeOutOfMemory  = C.GBLN_ERROR_OUT_OF_MEMORY
)

// value wraps a C GblnValue pointer with automatic cleanup.
type value struct {
	ptr *C.GblnValue
}

// free releases the C memory associated with this value.
func (v *value) free() {
	if v.ptr != nil {
		C.gbln_value_free(v.ptr)
		v.ptr = nil
	}
}

// newValue creates a managed value with automatic cleanup via finaliser.
func newValue(ptr *C.GblnValue) *value {
	if ptr == nil {
		return nil
	}
	v := &value{ptr: ptr}
	runtime.SetFinalizer(v, (*value).free)
	return v
}

// ffiParse parses a GBLN string via C FFI.
func ffiParse(input string) (*value, error) {
	cInput := C.CString(input)
	defer C.free(unsafe.Pointer(cInput))

	var outValue *C.GblnValue
	result := C.gbln_parse(cInput, &outValue)

	if result != errorCodeOK {
		msg := ffiGetLastError()
		return nil, &ParseError{Message: msg}
	}

	if outValue == nil {
		return nil, &ParseError{Message: "parse returned null pointer"}
	}

	return newValue(outValue), nil
}

// ffiToString serialises a GBLN value to string (MINI mode).
func ffiToString(v *value) (string, error) {
	if v == nil || v.ptr == nil {
		return "", &SerialiseError{Message: "null value pointer"}
	}

	var cStr *C.char
	result := C.gbln_to_string(v.ptr, &cStr)

	if result != errorCodeOK {
		msg := ffiGetLastError()
		return "", &SerialiseError{Message: msg}
	}

	if cStr == nil {
		return "", &SerialiseError{Message: "serialisation returned null"}
	}
	defer C.gbln_string_free(cStr)

	return C.GoString(cStr), nil
}

// ffiToStringPretty serialises a GBLN value to pretty string.
func ffiToStringPretty(v *value, indent int) (string, error) {
	if v == nil || v.ptr == nil {
		return "", &SerialiseError{Message: "null value pointer"}
	}

	var cStr *C.char
	result := C.gbln_to_string_pretty(v.ptr, C.size_t(indent), &cStr)

	if result != errorCodeOK {
		msg := ffiGetLastError()
		return "", &SerialiseError{Message: msg}
	}

	if cStr == nil {
		return "", &SerialiseError{Message: "serialisation returned null"}
	}
	defer C.gbln_string_free(cStr)

	return C.GoString(cStr), nil
}

// ffiGetType returns the type of a GBLN value.
func ffiGetType(v *value) C.GblnValueType {
	if v == nil || v.ptr == nil {
		return valueTypeNull
	}
	return C.gbln_value_type(v.ptr)
}

// ffiGetInt extracts an integer value.
func ffiGetInt(v *value) int64 {
	if v == nil || v.ptr == nil {
		return 0
	}
	return int64(C.gbln_value_as_i64(v.ptr))
}

// ffiGetUint extracts an unsigned integer value.
func ffiGetUint(v *value) uint64 {
	if v == nil || v.ptr == nil {
		return 0
	}
	return uint64(C.gbln_value_as_u64(v.ptr))
}

// ffiGetFloat extracts a float value.
func ffiGetFloat(v *value) float64 {
	if v == nil || v.ptr == nil {
		return 0.0
	}
	return float64(C.gbln_value_as_f64(v.ptr))
}

// ffiGetString extracts a string value.
func ffiGetString(v *value) string {
	if v == nil || v.ptr == nil {
		return ""
	}
	cStr := C.gbln_value_as_str(v.ptr)
	if cStr == nil {
		return ""
	}
	// Note: String is owned by value, don't free
	return C.GoString(cStr)
}

// ffiGetBool extracts a boolean value.
func ffiGetBool(v *value) bool {
	if v == nil || v.ptr == nil {
		return false
	}
	return bool(C.gbln_value_as_bool(v.ptr))
}

// ffiObjectKeys returns all keys of an object.
func ffiObjectKeys(v *value) []string {
	if v == nil || v.ptr == nil {
		return nil
	}

	var count C.size_t
	cKeys := C.gbln_object_keys(v.ptr, &count)
	if cKeys == nil || count == 0 {
		return nil
	}
	defer C.gbln_keys_free(cKeys)

	// Convert C array to Go slice
	keys := make([]string, int(count))
	keysSlice := (*[1 << 30]*C.char)(unsafe.Pointer(cKeys))[:count:count]

	for i, cKey := range keysSlice {
		keys[i] = C.GoString(cKey)
	}

	return keys
}

// ffiObjectGet retrieves a value from an object by key.
func ffiObjectGet(v *value, key string) *value {
	if v == nil || v.ptr == nil {
		return nil
	}

	cKey := C.CString(key)
	defer C.free(unsafe.Pointer(cKey))

	valPtr := C.gbln_object_get(v.ptr, cKey)
	if valPtr == nil {
		return nil
	}

	// Note: Don't set finaliser - value is owned by parent object
	return &value{ptr: valPtr}
}

// ffiArrayLen returns the length of an array.
func ffiArrayLen(v *value) int {
	if v == nil || v.ptr == nil {
		return 0
	}
	return int(C.gbln_array_len(v.ptr))
}

// ffiArrayGet retrieves an element from an array by index.
func ffiArrayGet(v *value, index int) *value {
	if v == nil || v.ptr == nil {
		return nil
	}

	valPtr := C.gbln_array_get(v.ptr, C.size_t(index))
	if valPtr == nil {
		return nil
	}

	// Note: Don't set finaliser - value is owned by parent array
	return &value{ptr: valPtr}
}

// ffiReadIO reads a GBLN file with automatic XZ decompression.
func ffiReadIO(path string) (*value, error) {
	cPath := C.CString(path)
	defer C.free(unsafe.Pointer(cPath))

	var outValue *C.GblnValue
	result := C.gbln_read_io(cPath, &outValue)

	if result != errorCodeOK {
		msg := ffiGetLastError()
		return nil, &IOError{
			Message: msg,
			Path:    path,
		}
	}

	if outValue == nil {
		return nil, &IOError{
			Message: "read returned null pointer",
			Path:    path,
		}
	}

	return newValue(outValue), nil
}

// ffiWriteIO writes a GBLN value to file with optional XZ compression.
func ffiWriteIO(v *value, path string, config *Config) error {
	if v == nil || v.ptr == nil {
		return &SerialiseError{Message: "null value pointer"}
	}

	cPath := C.CString(path)
	defer C.free(unsafe.Pointer(cPath))

	var cConfig *C.GblnConfig
	if config == nil {
		cConfig = C.gbln_config_new_io()
	} else {
		cConfig = C.gbln_config_new(
			C.bool(config.MiniMode),
			C.bool(config.Compress),
			C.int(config.CompressionLevel),
			C.size_t(config.Indent),
			C.bool(config.StripComments),
		)
	}
	defer C.gbln_config_free(cConfig)

	result := C.gbln_write_io(v.ptr, cPath, cConfig)

	if result != errorCodeOK {
		msg := ffiGetLastError()
		return &IOError{
			Message: msg,
			Path:    path,
		}
	}

	return nil
}

// ffiGetLastError retrieves the last error message from C FFI.
func ffiGetLastError() string {
	cMsg := C.gbln_last_error_message()
	if cMsg == nil {
		return "unknown error"
	}
	// Note: Don't free - managed by C FFI
	return C.GoString(cMsg)
}

// ffiNewObject creates an empty GBLN object.
func ffiNewObject() *value {
	ptr := C.gbln_value_new_object()
	if ptr == nil {
		return nil
	}
	return newValue(ptr)
}

// ffiNewArray creates an empty GBLN array.
func ffiNewArray() *value {
	ptr := C.gbln_value_new_array()
	if ptr == nil {
		return nil
	}
	return newValue(ptr)
}

// ffiObjectInsert inserts a key-value pair into an object.
func ffiObjectInsert(obj *value, key string, val *value) error {
	if obj == nil || obj.ptr == nil || val == nil || val.ptr == nil {
		return &SerialiseError{Message: "null pointer"}
	}

	cKey := C.CString(key)
	defer C.free(unsafe.Pointer(cKey))

	// Note: Ownership of val transfers to obj
	result := C.gbln_object_insert(obj.ptr, cKey, val.ptr)

	if result != errorCodeOK {
		msg := ffiGetLastError()
		return &SerialiseError{Message: msg}
	}

	// Prevent finaliser on val since ownership transferred
	runtime.SetFinalizer(val, nil)
	val.ptr = nil

	return nil
}

// ffiArrayPush appends a value to an array.
func ffiArrayPush(arr *value, val *value) error {
	if arr == nil || arr.ptr == nil || val == nil || val.ptr == nil {
		return &SerialiseError{Message: "null pointer"}
	}

	// Note: Ownership of val transfers to arr
	result := C.gbln_array_push(arr.ptr, val.ptr)

	if result != errorCodeOK {
		msg := ffiGetLastError()
		return &SerialiseError{Message: msg}
	}

	// Prevent finaliser on val since ownership transferred
	runtime.SetFinalizer(val, nil)
	val.ptr = nil

	return nil
}
