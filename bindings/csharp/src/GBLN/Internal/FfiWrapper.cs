// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.InteropServices;

namespace GBLN.Internal;

/// <summary>
/// P/Invoke declarations for libgbln C FFI.
/// Internal use only - not part of public API.
/// Maps all C functions from C FFI layer (Ticket #005).
/// </summary>
internal static class FfiWrapper
{
    private const string LibraryName = "gbln";

    // ==================== ERROR CODES ====================

    internal const int GBLN_OK = 0;
    internal const int GBLN_ERROR_UNEXPECTED_CHAR = 1;
    internal const int GBLN_ERROR_UNTERMINATED_STRING = 2;
    internal const int GBLN_ERROR_UNEXPECTED_TOKEN = 3;
    internal const int GBLN_ERROR_UNEXPECTED_EOF = 4;
    internal const int GBLN_ERROR_INVALID_SYNTAX = 5;
    internal const int GBLN_ERROR_INT_OUT_OF_RANGE = 6;
    internal const int GBLN_ERROR_STRING_TOO_LONG = 7;
    internal const int GBLN_ERROR_TYPE_MISMATCH = 8;
    internal const int GBLN_ERROR_INVALID_TYPE_HINT = 9;
    internal const int GBLN_ERROR_DUPLICATE_KEY = 10;
    internal const int GBLN_ERROR_NULL_POINTER = 11;
    internal const int GBLN_ERROR_IO = 12;

    // ==================== VALUE TYPES ====================

    internal enum ValueType : int
    {
        Null = 0,
        Bool = 1,
        I8 = 2,
        I16 = 3,
        I32 = 4,
        I64 = 5,
        U8 = 6,
        U16 = 7,
        U32 = 8,
        U64 = 9,
        F32 = 10,
        F64 = 11,
        Str = 12,
        Object = 13,
        Array = 14
    }

    // ==================== CORE FUNCTIONS ====================

    /// <summary>
    /// Parse GBLN string to value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    internal static extern int gbln_parse(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string input,
        out IntPtr outValue
    );

    /// <summary>
    /// Serialise value to GBLN MINI format.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_to_string(IntPtr value);

    /// <summary>
    /// Serialise value to pretty-printed GBLN format.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_to_string_pretty(IntPtr value);

    // ==================== MEMORY MANAGEMENT ====================

    /// <summary>
    /// Free GBLN value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void gbln_value_free(IntPtr value);

    /// <summary>
    /// Free C string.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void gbln_string_free(IntPtr str);

    /// <summary>
    /// Free keys array.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void gbln_keys_free(IntPtr keys);

    // ==================== ERROR HANDLING ====================

    /// <summary>
    /// Get last error message.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    [return: MarshalAs(UnmanagedType.LPUTF8Str)]
    internal static extern string? gbln_get_error_message();

    // ==================== TYPE INSPECTION ====================

    /// <summary>
    /// Get value type.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern ValueType gbln_value_type(IntPtr value);

    // ==================== VALUE EXTRACTION ====================

    /// <summary>
    /// Extract i8 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern sbyte gbln_value_as_i8(IntPtr value);

    /// <summary>
    /// Extract i16 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern short gbln_value_as_i16(IntPtr value);

    /// <summary>
    /// Extract i32 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int gbln_value_as_i32(IntPtr value);

    /// <summary>
    /// Extract i64 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern long gbln_value_as_i64(IntPtr value);

    /// <summary>
    /// Extract u8 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern byte gbln_value_as_u8(IntPtr value);

    /// <summary>
    /// Extract u16 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern ushort gbln_value_as_u16(IntPtr value);

    /// <summary>
    /// Extract u32 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern uint gbln_value_as_u32(IntPtr value);

    /// <summary>
    /// Extract u64 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern ulong gbln_value_as_u64(IntPtr value);

    /// <summary>
    /// Extract f32 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern float gbln_value_as_f32(IntPtr value);

    /// <summary>
    /// Extract f64 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern double gbln_value_as_f64(IntPtr value);

    /// <summary>
    /// Extract string value (UTF-8).
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    [return: MarshalAs(UnmanagedType.LPUTF8Str)]
    internal static extern string? gbln_value_as_str(IntPtr value);

    /// <summary>
    /// Extract boolean value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    internal static extern bool gbln_value_as_bool(IntPtr value);

    // ==================== OBJECT OPERATIONS ====================

    /// <summary>
    /// Get object length (number of keys).
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern nuint gbln_object_len(IntPtr value);

    /// <summary>
    /// Get all object keys as null-terminated string array.
    /// MUST call gbln_keys_free() afterwards!
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_object_keys(IntPtr value);

    /// <summary>
    /// Get value for key in object.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    internal static extern IntPtr gbln_object_get(
        IntPtr value,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string key
    );

    // ==================== ARRAY OPERATIONS ====================

    /// <summary>
    /// Get array length.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern nuint gbln_array_len(IntPtr value);

    /// <summary>
    /// Get array element at index.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_array_get(IntPtr value, nuint index);

    // ==================== VALUE CONSTRUCTORS ====================

    /// <summary>
    /// Create i8 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_i8(sbyte value);

    /// <summary>
    /// Create i16 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_i16(short value);

    /// <summary>
    /// Create i32 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_i32(int value);

    /// <summary>
    /// Create i64 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_i64(long value);

    /// <summary>
    /// Create u8 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_u8(byte value);

    /// <summary>
    /// Create u16 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_u16(ushort value);

    /// <summary>
    /// Create u32 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_u32(uint value);

    /// <summary>
    /// Create u64 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_u64(ulong value);

    /// <summary>
    /// Create f32 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_f32(float value);

    /// <summary>
    /// Create f64 value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_f64(double value);

    /// <summary>
    /// Create string value (UTF-8).
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    internal static extern IntPtr gbln_value_new_str(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string value,
        nuint maxLen
    );

    /// <summary>
    /// Create boolean value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_bool([MarshalAs(UnmanagedType.I1)] bool value);

    /// <summary>
    /// Create null value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_null();

    // ==================== BUILDERS ====================

    /// <summary>
    /// Create empty object.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_object();

    /// <summary>
    /// Insert key-value pair into object.
    /// On success, object takes ownership of value.
    /// On failure, caller must free both object and value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    internal static extern int gbln_object_insert(
        IntPtr obj,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string key,
        IntPtr value
    );

    /// <summary>
    /// Create empty array.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_array();

    /// <summary>
    /// Push value to array.
    /// On success, array takes ownership of value.
    /// On failure, caller must free both array and value.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int gbln_array_push(IntPtr arr, IntPtr value);

    // ==================== I/O OPERATIONS ====================

    /// <summary>
    /// Write value to file.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    internal static extern int gbln_write_io(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string path,
        IntPtr value,
        [MarshalAs(UnmanagedType.I1)] bool mini
    );

    /// <summary>
    /// Read value from file.
    /// </summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    internal static extern int gbln_read_io(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string path,
        out IntPtr outValue
    );
}
