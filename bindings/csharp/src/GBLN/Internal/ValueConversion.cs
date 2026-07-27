// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

using System.Collections;
using System.Runtime.InteropServices;
using System.Text;

namespace GBLN.Internal;

/// <summary>
/// Bidirectional conversion between C# and GBLN values.
/// Handles all 15 GBLN types.
/// </summary>
internal static class ValueConversion
{
    // ==================== GBLN → C# ====================

    /// <summary>
    /// Convert GBLN value to C# object.
    /// Returns Dictionary, List, or primitive value.
    /// </summary>
    internal static object? ToCSharp(ManagedValue managed)
    {
        var ptr = managed.Pointer;
        var type = FfiWrapper.gbln_value_type(ptr);

        return type switch
        {
            FfiWrapper.ValueType.Null => null,
            FfiWrapper.ValueType.Bool => FfiWrapper.gbln_value_as_bool(ptr),
            FfiWrapper.ValueType.I8 => (long)FfiWrapper.gbln_value_as_i8(ptr),
            FfiWrapper.ValueType.I16 => (long)FfiWrapper.gbln_value_as_i16(ptr),
            FfiWrapper.ValueType.I32 => (long)FfiWrapper.gbln_value_as_i32(ptr),
            FfiWrapper.ValueType.I64 => FfiWrapper.gbln_value_as_i64(ptr),
            FfiWrapper.ValueType.U8 => (long)FfiWrapper.gbln_value_as_u8(ptr),
            FfiWrapper.ValueType.U16 => (long)FfiWrapper.gbln_value_as_u16(ptr),
            FfiWrapper.ValueType.U32 => (long)FfiWrapper.gbln_value_as_u32(ptr),
            FfiWrapper.ValueType.U64 => (long)FfiWrapper.gbln_value_as_u64(ptr),
            FfiWrapper.ValueType.F32 => (double)FfiWrapper.gbln_value_as_f32(ptr),
            FfiWrapper.ValueType.F64 => FfiWrapper.gbln_value_as_f64(ptr),
            FfiWrapper.ValueType.Str => FfiWrapper.gbln_value_as_str(ptr),
            FfiWrapper.ValueType.Object => ObjectToCSharp(ptr),
            FfiWrapper.ValueType.Array => ArrayToCSharp(ptr),
            _ => throw new SerialiseException($"Unknown GBLN type: {type}")
        };
    }

    /// <summary>
    /// Convert GBLN object to C# Dictionary.
    /// </summary>
    private static Dictionary<string, object?> ObjectToCSharp(IntPtr objectPtr)
    {
        var len = (int)FfiWrapper.gbln_object_len(objectPtr);
        var dict = new Dictionary<string, object?>(len);

        if (len == 0)
        {
            return dict;
        }

        // Get all keys
        var keysPtr = FfiWrapper.gbln_object_keys(objectPtr);
        if (keysPtr == IntPtr.Zero)
        {
            return dict;
        }

        try
        {
            // Marshal string array from C
            var keys = new string[len];
            for (int i = 0; i < len; i++)
            {
                var stringPtr = Marshal.ReadIntPtr(keysPtr, i * IntPtr.Size);
                keys[i] = Marshal.PtrToStringUTF8(stringPtr) ?? "";
            }

            // Get value for each key
            foreach (var key in keys)
            {
                var valuePtr = FfiWrapper.gbln_object_get(objectPtr, key);
                if (valuePtr == IntPtr.Zero)
                {
                    dict[key] = null;
                }
                else
                {
                    // Don't free valuePtr - object owns it
                    using var managed = new ManagedValue(valuePtr);
                    dict[key] = ToCSharp(managed);
                }
            }
        }
        finally
        {
            // CRITICAL: Always free keys array
            FfiWrapper.gbln_keys_free(keysPtr);
        }

        return dict;
    }

    /// <summary>
    /// Convert GBLN array to C# List.
    /// </summary>
    private static List<object?> ArrayToCSharp(IntPtr arrayPtr)
    {
        var len = (int)FfiWrapper.gbln_array_len(arrayPtr);
        var list = new List<object?>(len);

        for (nuint i = 0; i < (nuint)len; i++)
        {
            var elementPtr = FfiWrapper.gbln_array_get(arrayPtr, i);
            if (elementPtr == IntPtr.Zero)
            {
                list.Add(null);
            }
            else
            {
                // Don't free elementPtr - array owns it
                using var managed = new ManagedValue(elementPtr);
                list.Add(ToCSharp(managed));
            }
        }

        return list;
    }

    // ==================== C# → GBLN ====================

    /// <summary>
    /// Convert C# object to GBLN value.
    /// Auto-selects appropriate GBLN type.
    /// </summary>
    internal static ManagedValue FromCSharp(object? value)
    {
        return value switch
        {
            null => new ManagedValue(FfiWrapper.gbln_value_new_null()),
            bool b => new ManagedValue(FfiWrapper.gbln_value_new_bool(b)),
            string s => StringToGbln(s),

            // Integers - auto-select smallest type
            sbyte i8 => new ManagedValue(FfiWrapper.gbln_value_new_i8(i8)),
            short i16 => new ManagedValue(FfiWrapper.gbln_value_new_i16(i16)),
            int i32 => new ManagedValue(FfiWrapper.gbln_value_new_i32(i32)),
            long i64 => IntegerToGbln(i64),

            byte u8 => new ManagedValue(FfiWrapper.gbln_value_new_u8(u8)),
            ushort u16 => new ManagedValue(FfiWrapper.gbln_value_new_u16(u16)),
            uint u32 => new ManagedValue(FfiWrapper.gbln_value_new_u32(u32)),
            ulong u64 => new ManagedValue(FfiWrapper.gbln_value_new_u64(u64)),

            // Floats
            float f32 => new ManagedValue(FfiWrapper.gbln_value_new_f32(f32)),
            double f64 => new ManagedValue(FfiWrapper.gbln_value_new_f64(f64)),

            // Complex types
            IDictionary<string, object?> dict => DictionaryToGbln(dict),
            IEnumerable enumerable => EnumerableToGbln(enumerable),

            _ => throw new SerialiseException(
                $"Cannot convert C# type {value.GetType().Name} to GBLN. " +
                $"Supported: int, long, float, double, string, bool, null, Dictionary, List"
            )
        };
    }

    /// <summary>
    /// Convert integer to GBLN with auto-type selection.
    /// </summary>
    private static ManagedValue IntegerToGbln(long value)
    {
        // Signed
        if (value < 0)
        {
            if (value >= sbyte.MinValue)
                return new ManagedValue(FfiWrapper.gbln_value_new_i8((sbyte)value));
            else if (value >= short.MinValue)
                return new ManagedValue(FfiWrapper.gbln_value_new_i16((short)value));
            else if (value >= int.MinValue)
                return new ManagedValue(FfiWrapper.gbln_value_new_i32((int)value));
            else
                return new ManagedValue(FfiWrapper.gbln_value_new_i64(value));
        }
        // Unsigned
        else
        {
            if (value <= byte.MaxValue)
                return new ManagedValue(FfiWrapper.gbln_value_new_u8((byte)value));
            else if (value <= ushort.MaxValue)
                return new ManagedValue(FfiWrapper.gbln_value_new_u16((ushort)value));
            else if (value <= uint.MaxValue)
                return new ManagedValue(FfiWrapper.gbln_value_new_u32((uint)value));
            else
                return new ManagedValue(FfiWrapper.gbln_value_new_u64((ulong)value));
        }
    }

    /// <summary>
    /// Convert string to GBLN with auto-size selection.
    /// </summary>
    private static ManagedValue StringToGbln(string str)
    {
        // Count UTF-8 characters (not bytes!)
        var charCount = str.Length; // C# string length is character count

        nuint maxLen;
        if (charCount <= 64)
            maxLen = 64;
        else if (charCount <= 256)
            maxLen = 256;
        else if (charCount <= 1024)
            maxLen = 1024;
        else
            throw new SerialiseException(
                $"String too long: {charCount} characters (max 1024). " +
                $"String: {str.Substring(0, Math.Min(50, str.Length))}..."
            );

        var ptr = FfiWrapper.gbln_value_new_str(str, maxLen);
        if (ptr == IntPtr.Zero)
        {
            throw new SerialiseException("Failed to create GBLN string value");
        }

        return new ManagedValue(ptr);
    }

    /// <summary>
    /// Convert Dictionary to GBLN object.
    /// </summary>
    private static ManagedValue DictionaryToGbln(IDictionary<string, object?> dict)
    {
        var objPtr = FfiWrapper.gbln_value_new_object();
        if (objPtr == IntPtr.Zero)
        {
            throw new SerialiseException("Failed to create GBLN object");
        }

        var obj = new ManagedValue(objPtr);

        try
        {
            foreach (var (key, value) in dict)
            {
                using var gblnValue = FromCSharp(value);

                var result = FfiWrapper.gbln_object_insert(
                    obj.Pointer,
                    key,
                    gblnValue.Pointer
                );

                if (result != FfiWrapper.GBLN_OK)
                {
                    var errorMsg = FfiWrapper.gbln_get_error_message();
                    throw new SerialiseException(
                        $"Failed to insert key '{key}' into object: {errorMsg}"
                    );
                }

                // Success: object owns value now
                // Don't dispose gblnValue (using will do it, but it's safe)
            }

            return obj;
        }
        catch
        {
            obj.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Convert IEnumerable to GBLN array.
    /// </summary>
    private static ManagedValue EnumerableToGbln(IEnumerable enumerable)
    {
        var arrPtr = FfiWrapper.gbln_value_new_array();
        if (arrPtr == IntPtr.Zero)
        {
            throw new SerialiseException("Failed to create GBLN array");
        }

        var arr = new ManagedValue(arrPtr);

        try
        {
            foreach (var item in enumerable)
            {
                using var gblnValue = FromCSharp(item);

                var result = FfiWrapper.gbln_array_push(
                    arr.Pointer,
                    gblnValue.Pointer
                );

                if (result != FfiWrapper.GBLN_OK)
                {
                    var errorMsg = FfiWrapper.gbln_get_error_message();
                    throw new SerialiseException(
                        $"Failed to push element to array: {errorMsg}"
                    );
                }

                // Success: array owns value now
            }

            return arr;
        }
        catch
        {
            arr.Dispose();
            throw;
        }
    }
}
