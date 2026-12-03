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
    /// Convert an owned GBLN value to a C# object.
    /// </summary>
    internal static object? ToCSharp(ManagedValue managed) => ToCSharp(managed.Pointer);

    /// <summary>
    /// Convert a GBLN value to a C# object. The pointer is only read, never
    /// freed: children of objects and arrays belong to their parent.
    /// Untyped values arrive as the type they are inferred as.
    /// </summary>
    private static object? ToCSharp(IntPtr ptr)
    {
        var type = FfiWrapper.gbln_value_type(ptr);
        return type switch
        {
            FfiWrapper.ValueType.Null => null,
            FfiWrapper.ValueType.Bool => FfiWrapper.gbln_value_as_bool(ptr, out _),
            FfiWrapper.ValueType.I8 => (long)FfiWrapper.gbln_value_as_i8(ptr, out _),
            FfiWrapper.ValueType.I16 => (long)FfiWrapper.gbln_value_as_i16(ptr, out _),
            FfiWrapper.ValueType.I32 => (long)FfiWrapper.gbln_value_as_i32(ptr, out _),
            FfiWrapper.ValueType.I64 => FfiWrapper.gbln_value_as_i64(ptr, out _),
            FfiWrapper.ValueType.U8 => (long)FfiWrapper.gbln_value_as_u8(ptr, out _),
            FfiWrapper.ValueType.U16 => (long)FfiWrapper.gbln_value_as_u16(ptr, out _),
            FfiWrapper.ValueType.U32 => (long)FfiWrapper.gbln_value_as_u32(ptr, out _),
            FfiWrapper.ValueType.U64 => FfiWrapper.gbln_value_as_u64(ptr, out _), // ulong: u64 exceeds long
            FfiWrapper.ValueType.F32 => (double)FfiWrapper.gbln_value_as_f32(ptr, out _),
            FfiWrapper.ValueType.F64 => FfiWrapper.gbln_value_as_f64(ptr, out _),
            FfiWrapper.ValueType.Str => FfiWrapper.TakeString(FfiWrapper.gbln_value_as_string(ptr, out _)),
            FfiWrapper.ValueType.Object => ObjectToCSharp(ptr),
            FfiWrapper.ValueType.Array => ArrayToCSharp(ptr),
            _ => throw new SerialiseException($"Unknown GBLN type: {type}")
        };
    }

    /// <summary>
    /// Convert a GBLN object to a Dictionary, keys in document order.
    /// </summary>
    private static Dictionary<string, object?> ObjectToCSharp(IntPtr objectPtr)
    {
        var keysPtr = FfiWrapper.gbln_object_keys(objectPtr, out var count);
        var dict = new Dictionary<string, object?>((int)count);
        if (keysPtr == IntPtr.Zero)
        {
            return dict;
        }

        try
        {
            for (var i = 0; i < (int)count; i++)
            {
                var key = Marshal.PtrToStringUTF8(Marshal.ReadIntPtr(keysPtr, i * IntPtr.Size)) ?? "";
                var valuePtr = FfiWrapper.gbln_object_get(objectPtr, key);
                dict[key] = valuePtr == IntPtr.Zero ? null : ToCSharp(valuePtr);
            }
        }
        finally
        {
            FfiWrapper.gbln_keys_free(keysPtr, count);
        }
        return dict;
    }

    /// <summary>
    /// Convert a GBLN array (mixed, object or typed) to a List.
    /// </summary>
    private static List<object?> ArrayToCSharp(IntPtr arrayPtr)
    {
        var len = FfiWrapper.gbln_array_len(arrayPtr);
        var list = new List<object?>((int)len);
        for (nuint i = 0; i < len; i++)
        {
            var elementPtr = FfiWrapper.gbln_array_get(arrayPtr, i);
            list.Add(elementPtr == IntPtr.Zero ? null : ToCSharp(elementPtr));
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

            // Integers: the smallest type of the same signedness
            sbyte i8 => SignedToGbln(i8),
            short i16 => SignedToGbln(i16),
            int i32 => SignedToGbln(i32),
            long i64 => SignedToGbln(i64),
            byte u8 => UnsignedToGbln(u8),
            ushort u16 => UnsignedToGbln(u16),
            uint u32 => UnsignedToGbln(u32),
            ulong u64 => UnsignedToGbln(u64),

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
    /// A signed C# integer becomes the smallest signed GBLN type that holds
    /// it, so it stays signed on the way back.
    /// </summary>
    private static ManagedValue SignedToGbln(long value)
    {
        if (value >= sbyte.MinValue && value <= sbyte.MaxValue)
            return new ManagedValue(FfiWrapper.gbln_value_new_i8((sbyte)value));
        if (value >= short.MinValue && value <= short.MaxValue)
            return new ManagedValue(FfiWrapper.gbln_value_new_i16((short)value));
        if (value >= int.MinValue && value <= int.MaxValue)
            return new ManagedValue(FfiWrapper.gbln_value_new_i32((int)value));
        return new ManagedValue(FfiWrapper.gbln_value_new_i64(value));
    }

    /// <summary>
    /// An unsigned C# integer becomes the smallest unsigned GBLN type that
    /// holds it.
    /// </summary>
    private static ManagedValue UnsignedToGbln(ulong value)
    {
        if (value <= byte.MaxValue)
            return new ManagedValue(FfiWrapper.gbln_value_new_u8((byte)value));
        if (value <= ushort.MaxValue)
            return new ManagedValue(FfiWrapper.gbln_value_new_u16((ushort)value));
        if (value <= uint.MaxValue)
            return new ManagedValue(FfiWrapper.gbln_value_new_u32((uint)value));
        return new ManagedValue(FfiWrapper.gbln_value_new_u64(value));
    }

    /// <summary>
    /// Convert string to GBLN with auto-size selection.
    /// </summary>
    private static ManagedValue StringToGbln(string str)
    {
        // Count UTF-8 characters (not bytes!)
        var charCount = str.EnumerateRunes().Count(); // Unicode scalar values, as GBLN counts

        nuint maxLen;
        if (charCount <= 64)
            maxLen = 64;
        else if (charCount <= 256)
            maxLen = 256;
        else if (charCount <= 1024)
            maxLen = 1024;
        else
            maxLen = (nuint)charCount; // GBLN 1.0.1 allows any s<n>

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
                    var errorMsg = FfiWrapper.LastErrorMessage();
                    throw new SerialiseException(
                        $"Failed to insert key '{key}' into object: {errorMsg}"
                    );
                }
                gblnValue.Release(); // the object owns it now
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
                    var errorMsg = FfiWrapper.LastErrorMessage();
                    throw new SerialiseException(
                        $"Failed to push element to array: {errorMsg}"
                    );
                }
                gblnValue.Release(); // the array owns it now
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
