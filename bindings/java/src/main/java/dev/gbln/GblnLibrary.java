// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln;

import com.sun.jna.*;
import com.sun.jna.ptr.PointerByReference;

/**
 * JNA interface to libgbln C FFI.
 *
 * Maps all C functions from the GBLN C FFI layer.
 * Internal use only - not part of public API.
 *
 * @see <a href="https://github.com/gbln-org/gbln-ffi">gbln-ffi</a>
 */
interface GblnLibrary extends Library {

    /**
     * Singleton instance loaded via NativeLibLoader.
     */
    GblnLibrary INSTANCE = NativeLibLoader.load();

    // ========================================================================
    // Error Codes (from C FFI)
    // ========================================================================

    int GBLN_OK = 0;
    int GBLN_ERROR_UNEXPECTED_CHAR = 1;
    int GBLN_ERROR_UNTERMINATED_STRING = 2;
    int GBLN_ERROR_UNEXPECTED_TOKEN = 3;
    int GBLN_ERROR_UNEXPECTED_EOF = 4;
    int GBLN_ERROR_INVALID_SYNTAX = 5;
    int GBLN_ERROR_INT_OUT_OF_RANGE = 6;
    int GBLN_ERROR_STRING_TOO_LONG = 7;
    int GBLN_ERROR_TYPE_MISMATCH = 8;
    int GBLN_ERROR_INVALID_TYPE_HINT = 9;
    int GBLN_ERROR_DUPLICATE_KEY = 10;
    int GBLN_ERROR_NULL_POINTER = 11;
    int GBLN_ERROR_IO = 12;

    // ========================================================================
    // Value Types (from C FFI)
    // ========================================================================

    int GBLN_TYPE_NULL = 0;
    int GBLN_TYPE_BOOL = 1;
    int GBLN_TYPE_I8 = 2;
    int GBLN_TYPE_I16 = 3;
    int GBLN_TYPE_I32 = 4;
    int GBLN_TYPE_I64 = 5;
    int GBLN_TYPE_U8 = 6;
    int GBLN_TYPE_U16 = 7;
    int GBLN_TYPE_U32 = 8;
    int GBLN_TYPE_U64 = 9;
    int GBLN_TYPE_F32 = 10;
    int GBLN_TYPE_F64 = 11;
    int GBLN_TYPE_STR = 12;
    int GBLN_TYPE_OBJECT = 13;
    int GBLN_TYPE_ARRAY = 14;

    // ========================================================================
    // Core Functions
    // ========================================================================

    /**
     * Parse GBLN string to value.
     *
     * @param input GBLN-formatted string
     * @param outValue Pointer to receive parsed value
     * @return Error code (GBLN_OK on success)
     */
    int gbln_parse(String input, PointerByReference outValue);

    /**
     * Serialise value to GBLN string (MINI mode).
     *
     * @param value Value pointer
     * @return GBLN string (must be freed with gbln_string_free)
     */
    Pointer gbln_to_string(Pointer value);

    /**
     * Serialise value to GBLN string (pretty-printed).
     *
     * @param value Value pointer
     * @param indent Indentation spaces
     * @return GBLN string (must be freed with gbln_string_free)
     */
    Pointer gbln_to_string_pretty(Pointer value, NativeLong indent);

    // ========================================================================
    // Memory Management
    // ========================================================================

    /**
     * Free GBLN value.
     *
     * @param value Value pointer
     */
    void gbln_value_free(Pointer value);

    /**
     * Free GBLN string.
     *
     * @param str String pointer
     */
    void gbln_string_free(Pointer str);

    /**
     * Free keys array.
     *
     * @param keys Keys pointer
     */
    void gbln_keys_free(Pointer keys);

    // ========================================================================
    // Error Handling
    // ========================================================================

    /**
     * Get last error message.
     *
     * @return Error message string
     */
    String gbln_get_error_message();

    // ========================================================================
    // Type Inspection
    // ========================================================================

    /**
     * Get value type.
     *
     * @param value Value pointer
     * @return Type code (GBLN_TYPE_*)
     */
    int gbln_value_type(Pointer value);

    // ========================================================================
    // Value Extraction
    // ========================================================================

    /**
     * Extract i8 value.
     *
     * @param value Value pointer
     * @return Byte value
     */
    byte gbln_value_as_i8(Pointer value);

    /**
     * Extract i16 value.
     *
     * @param value Value pointer
     * @return Short value
     */
    short gbln_value_as_i16(Pointer value);

    /**
     * Extract i32 value.
     *
     * @param value Value pointer
     * @return Int value
     */
    int gbln_value_as_i32(Pointer value);

    /**
     * Extract i64 value.
     *
     * @param value Value pointer
     * @return Long value
     */
    long gbln_value_as_i64(Pointer value);

    /**
     * Extract u8 value.
     *
     * @param value Value pointer
     * @return Unsigned byte as short
     */
    short gbln_value_as_u8(Pointer value);

    /**
     * Extract u16 value.
     *
     * @param value Value pointer
     * @return Unsigned short as int
     */
    int gbln_value_as_u16(Pointer value);

    /**
     * Extract u32 value.
     *
     * @param value Value pointer
     * @return Unsigned int as long
     */
    long gbln_value_as_u32(Pointer value);

    /**
     * Extract u64 value.
     *
     * @param value Value pointer
     * @return Unsigned long as long
     */
    long gbln_value_as_u64(Pointer value);

    /**
     * Extract f32 value.
     *
     * @param value Value pointer
     * @return Float value
     */
    float gbln_value_as_f32(Pointer value);

    /**
     * Extract f64 value.
     *
     * @param value Value pointer
     * @return Double value
     */
    double gbln_value_as_f64(Pointer value);

    /**
     * Extract string value.
     *
     * @param value Value pointer
     * @return String value (owned by value, don't free separately)
     */
    String gbln_value_as_str(Pointer value);

    /**
     * Extract boolean value.
     *
     * @param value Value pointer
     * @return Boolean value
     */
    boolean gbln_value_as_bool(Pointer value);

    // ========================================================================
    // Object Operations
    // ========================================================================

    /**
     * Get object length (number of keys).
     *
     * @param value Object pointer
     * @return Number of keys
     */
    NativeLong gbln_object_len(Pointer value);

    /**
     * Get object keys.
     *
     * @param value Object pointer
     * @return Pointer to keys array (must be freed with gbln_keys_free)
     */
    Pointer gbln_object_keys(Pointer value);

    /**
     * Get value from object by key.
     *
     * @param value Object pointer
     * @param key Key string
     * @return Value pointer (owned by object, don't free separately)
     */
    Pointer gbln_object_get(Pointer value, String key);

    // ========================================================================
    // Array Operations
    // ========================================================================

    /**
     * Get array length.
     *
     * @param value Array pointer
     * @return Array length
     */
    NativeLong gbln_array_len(Pointer value);

    /**
     * Get value from array by index.
     *
     * @param value Array pointer
     * @param index Array index
     * @return Value pointer (owned by array, don't free separately)
     */
    Pointer gbln_array_get(Pointer value, NativeLong index);

    // ========================================================================
    // Value Constructors (for Java → GBLN conversion)
    // ========================================================================

    /**
     * Create i8 value.
     *
     * @param value Byte value
     * @return Value pointer (must be freed)
     */
    Pointer gbln_value_new_i8(byte value);

    /**
     * Create i16 value.
     *
     * @param value Short value
     * @return Value pointer (must be freed)
     */
    Pointer gbln_value_new_i16(short value);

    /**
     * Create i32 value.
     *
     * @param value Int value
     * @return Value pointer (must be freed)
     */
    Pointer gbln_value_new_i32(int value);

    /**
     * Create i64 value.
     *
     * @param value Long value
     * @return Value pointer (must be freed)
     */
    Pointer gbln_value_new_i64(long value);

    /**
     * Create u8 value.
     *
     * @param value Unsigned byte
     * @return Value pointer (must be freed)
     */
    Pointer gbln_value_new_u8(short value);

    /**
     * Create u16 value.
     *
     * @param value Unsigned short
     * @return Value pointer (must be freed)
     */
    Pointer gbln_value_new_u16(int value);

    /**
     * Create u32 value.
     *
     * @param value Unsigned int
     * @return Value pointer (must be freed)
     */
    Pointer gbln_value_new_u32(long value);

    /**
     * Create u64 value.
     *
     * @param value Unsigned long
     * @return Value pointer (must be freed)
     */
    Pointer gbln_value_new_u64(long value);

    /**
     * Create f32 value.
     *
     * @param value Float value
     * @return Value pointer (must be freed)
     */
    Pointer gbln_value_new_f32(float value);

    /**
     * Create f64 value.
     *
     * @param value Double value
     * @return Value pointer (must be freed)
     */
    Pointer gbln_value_new_f64(double value);

    /**
     * Create string value.
     *
     * @param value String value
     * @param maxLen Maximum length
     * @return Value pointer (must be freed)
     */
    Pointer gbln_value_new_str(String value, NativeLong maxLen);

    /**
     * Create boolean value.
     *
     * @param value Boolean value
     * @return Value pointer (must be freed)
     */
    Pointer gbln_value_new_bool(boolean value);

    /**
     * Create null value.
     *
     * @return Value pointer (must be freed)
     */
    Pointer gbln_value_new_null();

    // ========================================================================
    // Builders (for complex types)
    // ========================================================================

    /**
     * Create empty object.
     *
     * @return Object pointer (must be freed)
     */
    Pointer gbln_value_new_object();

    /**
     * Insert key-value pair into object.
     *
     * @param object Object pointer
     * @param key Key string
     * @param value Value pointer (ownership transfers to object on success)
     * @return Error code (GBLN_OK on success)
     */
    int gbln_object_insert(Pointer object, String key, Pointer value);

    /**
     * Create empty array.
     *
     * @return Array pointer (must be freed)
     */
    Pointer gbln_value_new_array();

    /**
     * Push value to array.
     *
     * @param array Array pointer
     * @param value Value pointer (ownership transfers to array on success)
     * @return Error code (GBLN_OK on success)
     */
    int gbln_array_push(Pointer array, Pointer value);

    // ========================================================================
    // I/O Functions (from Ticket #006)
    // ========================================================================

    /**
     * Write value to file (MINI + XZ compressed).
     *
     * @param value Value pointer
     * @param path File path
     * @param config Config pointer (or null for defaults)
     * @return Error code (GBLN_OK on success)
     */
    int gbln_write_io(Pointer value, String path, Pointer config);

    /**
     * Read value from file (auto-detects format).
     *
     * @param path File path
     * @param outValue Pointer to receive parsed value
     * @return Error code (GBLN_OK on success)
     */
    int gbln_read_io(String path, PointerByReference outValue);
}
