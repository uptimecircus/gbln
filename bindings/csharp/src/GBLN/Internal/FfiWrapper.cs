// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.InteropServices;

namespace GBLN.Internal;

/// <summary>
/// P/Invoke declarations of the GBLN C FFI, one for one with
/// core/ffi/include/gbln.h (FFI 0.10.1). C bool is one byte: every bool
/// crossing the boundary is marshalled as I1.
/// </summary>
internal static class FfiWrapper
{
    private const string LibraryName = "gbln";

    // ==================== ERROR CODES (enum GblnErrorCode) ====================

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
    internal const int GBLN_ERROR_INVALID_ENCODING = 13;
    internal const int GBLN_ERROR_NESTING_TOO_DEEP = 14;

    // ==================== VALUE TYPES (enum GblnValueType) ====================

    internal enum ValueType : int
    {
        I8 = 0,
        I16 = 1,
        I32 = 2,
        I64 = 3,
        U8 = 4,
        U16 = 5,
        U32 = 6,
        U64 = 7,
        F32 = 8,
        F64 = 9,
        Str = 10,
        Bool = 11,
        Null = 12,
        Object = 13,
        Array = 14
    }

    // ==================== PARSE, WRITE, FREE ====================

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int gbln_parse([MarshalAs(UnmanagedType.LPUTF8Str)] string input, out IntPtr outValue);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void gbln_value_free(IntPtr value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_to_string(IntPtr value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_to_string_pretty(IntPtr value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void gbln_string_free(IntPtr s);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_last_error_message();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_last_error_suggestion();

    // ==================== INSPECTION (pointers returned are borrowed) ====================

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern ValueType gbln_value_type(IntPtr value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern nuint gbln_object_len(IntPtr value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_object_keys(IntPtr value, out nuint outCount);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void gbln_keys_free(IntPtr keys, nuint count);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_object_get(IntPtr value, [MarshalAs(UnmanagedType.LPUTF8Str)] string key);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern nuint gbln_array_len(IntPtr value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_array_get(IntPtr value, nuint index);

    // ==================== ACCESSORS (ok is false on a type mismatch) ====================

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern sbyte gbln_value_as_i8(IntPtr value, [MarshalAs(UnmanagedType.I1)] out bool ok);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern short gbln_value_as_i16(IntPtr value, [MarshalAs(UnmanagedType.I1)] out bool ok);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int gbln_value_as_i32(IntPtr value, [MarshalAs(UnmanagedType.I1)] out bool ok);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern long gbln_value_as_i64(IntPtr value, [MarshalAs(UnmanagedType.I1)] out bool ok);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern byte gbln_value_as_u8(IntPtr value, [MarshalAs(UnmanagedType.I1)] out bool ok);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern ushort gbln_value_as_u16(IntPtr value, [MarshalAs(UnmanagedType.I1)] out bool ok);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern uint gbln_value_as_u32(IntPtr value, [MarshalAs(UnmanagedType.I1)] out bool ok);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern ulong gbln_value_as_u64(IntPtr value, [MarshalAs(UnmanagedType.I1)] out bool ok);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern float gbln_value_as_f32(IntPtr value, [MarshalAs(UnmanagedType.I1)] out bool ok);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern double gbln_value_as_f64(IntPtr value, [MarshalAs(UnmanagedType.I1)] out bool ok);

    /// <summary>Returns a string the caller frees with gbln_string_free; use <see cref="TakeString"/>.</summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_as_string(IntPtr value, [MarshalAs(UnmanagedType.I1)] out bool ok);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    internal static extern bool gbln_value_as_bool(IntPtr value, [MarshalAs(UnmanagedType.I1)] out bool ok);

    // ==================== CONSTRUCTORS (the caller owns the result) ====================

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_i8(sbyte value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_i16(short value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_i32(int value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_i64(long value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_u8(byte value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_u16(ushort value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_u32(uint value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_u64(ulong value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_f32(float value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_f64(double value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_str([MarshalAs(UnmanagedType.LPUTF8Str)] string value, nuint maxLen);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_bool([MarshalAs(UnmanagedType.I1)] bool value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_null();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_object();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_value_new_array();

    /// <summary>Takes ownership of <paramref name="value"/> on success.</summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int gbln_object_insert(IntPtr obj, [MarshalAs(UnmanagedType.LPUTF8Str)] string key, IntPtr value);

    /// <summary>Takes ownership of <paramref name="value"/> on success.</summary>
    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int gbln_array_push(IntPtr array, IntPtr value);

    // ==================== CONFIGURATION AND I/O ====================

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr gbln_config_new(
        [MarshalAs(UnmanagedType.I1)] bool miniMode,
        [MarshalAs(UnmanagedType.I1)] bool compress,
        byte compressionLevel,
        nuint indent,
        [MarshalAs(UnmanagedType.I1)] bool stripComments);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void gbln_config_free(IntPtr config);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int gbln_write_io(IntPtr value, [MarshalAs(UnmanagedType.LPUTF8Str)] string path, IntPtr config);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int gbln_read_io([MarshalAs(UnmanagedType.LPUTF8Str)] string path, out IntPtr outValue);

    // ==================== OWNED STRINGS ====================

    /// <summary>Read a UTF-8 string the library allocated, and free it.</summary>
    internal static string? TakeString(IntPtr ptr)
    {
        if (ptr == IntPtr.Zero)
        {
            return null;
        }
        try
        {
            return Marshal.PtrToStringUTF8(ptr);
        }
        finally
        {
            gbln_string_free(ptr);
        }
    }

    /// <summary>The message of the last error on this thread, if any.</summary>
    internal static string? LastErrorMessage() => TakeString(gbln_last_error_message());
}
