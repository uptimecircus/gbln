// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln;

import com.sun.jna.NativeLong;
import com.sun.jna.Pointer;
import dev.gbln.exception.SerialiseException;
import dev.gbln.internal.ManagedValue;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * Bidirectional conversion between Java and GBLN values.
 *
 * Handles conversion of:
 * - Java primitives ↔ GBLN primitives
 * - Java Map ↔ GBLN Object
 * - Java List ↔ GBLN Array
 *
 * Internal use only.
 */
final class ValueConversion {

    private ValueConversion() {
        // Utility class
    }

    // ========================================================================
    // GBLN → Java Conversion
    // ========================================================================

    /**
     * Convert GBLN value to Java object.
     *
     * @param managed Managed GBLN value
     * @return Java object (Map, List, or primitive)
     * @throws SerialiseException if conversion fails
     */
    static Object toJava(ManagedValue managed) throws SerialiseException {
        Pointer ptr = managed.getPointer();
        int type = GblnLibrary.INSTANCE.gbln_value_type(ptr);

        switch (type) {
            case GblnLibrary.GBLN_TYPE_NULL:
                return null;

            case GblnLibrary.GBLN_TYPE_BOOL:
                return GblnLibrary.INSTANCE.gbln_value_as_bool(ptr);

            case GblnLibrary.GBLN_TYPE_I8:
                return (long) GblnLibrary.INSTANCE.gbln_value_as_i8(ptr);

            case GblnLibrary.GBLN_TYPE_I16:
                return (long) GblnLibrary.INSTANCE.gbln_value_as_i16(ptr);

            case GblnLibrary.GBLN_TYPE_I32:
                return (long) GblnLibrary.INSTANCE.gbln_value_as_i32(ptr);

            case GblnLibrary.GBLN_TYPE_I64:
                return GblnLibrary.INSTANCE.gbln_value_as_i64(ptr);

            case GblnLibrary.GBLN_TYPE_U8:
                return (long) GblnLibrary.INSTANCE.gbln_value_as_u8(ptr);

            case GblnLibrary.GBLN_TYPE_U16:
                return (long) GblnLibrary.INSTANCE.gbln_value_as_u16(ptr);

            case GblnLibrary.GBLN_TYPE_U32:
                return GblnLibrary.INSTANCE.gbln_value_as_u32(ptr);

            case GblnLibrary.GBLN_TYPE_U64:
                return GblnLibrary.INSTANCE.gbln_value_as_u64(ptr);

            case GblnLibrary.GBLN_TYPE_F32:
                return (double) GblnLibrary.INSTANCE.gbln_value_as_f32(ptr);

            case GblnLibrary.GBLN_TYPE_F64:
                return GblnLibrary.INSTANCE.gbln_value_as_f64(ptr);

            case GblnLibrary.GBLN_TYPE_STR:
                return GblnLibrary.INSTANCE.gbln_value_as_str(ptr);

            case GblnLibrary.GBLN_TYPE_OBJECT:
                return objectToJava(ptr);

            case GblnLibrary.GBLN_TYPE_ARRAY:
                return arrayToJava(ptr);

            default:
                throw new SerialiseException("Unknown GBLN type: " + type);
        }
    }

    /**
     * Convert GBLN object to Java Map.
     *
     * @param objectPtr Object pointer
     * @return Java Map
     * @throws SerialiseException if conversion fails
     */
    private static Map<String, Object> objectToJava(Pointer objectPtr) throws SerialiseException {
        Map<String, Object> map = new HashMap<>();

        // Get keys
        Pointer keysPtr = GblnLibrary.INSTANCE.gbln_object_keys(objectPtr);
        if (keysPtr == null) {
            return map; // Empty object
        }

        try {
            // Get object length
            long len = GblnLibrary.INSTANCE.gbln_object_len(objectPtr).longValue();

            // Extract keys array
            String[] keys = keysPtr.getStringArray(0, (int) len);

            // Iterate keys and extract values
            for (String key : keys) {
                Pointer valuePtr = GblnLibrary.INSTANCE.gbln_object_get(objectPtr, key);
                if (valuePtr != null) {
                    // Wrap in ManagedValue for recursive conversion
                    // Note: Don't close - valuePtr is owned by parent object
                    ManagedValue managed = new ManagedValue(valuePtr) {
                        @Override
                        public void close() {
                            // Override to prevent freeing - parent owns this
                        }
                    };
                    map.put(key, toJava(managed));
                }
            }

            return map;

        } finally {
            // Always free keys array
            GblnLibrary.INSTANCE.gbln_keys_free(keysPtr);
        }
    }

    /**
     * Convert GBLN array to Java List.
     *
     * @param arrayPtr Array pointer
     * @return Java List
     * @throws SerialiseException if conversion fails
     */
    private static List<Object> arrayToJava(Pointer arrayPtr) throws SerialiseException {
        List<Object> list = new ArrayList<>();

        // Get array length
        long len = GblnLibrary.INSTANCE.gbln_array_len(arrayPtr).longValue();

        // Extract each element
        for (long i = 0; i < len; i++) {
            Pointer valuePtr = GblnLibrary.INSTANCE.gbln_array_get(arrayPtr, new NativeLong(i));
            if (valuePtr != null) {
                // Wrap in ManagedValue for recursive conversion
                // Note: Don't close - valuePtr is owned by parent array
                ManagedValue managed = new ManagedValue(valuePtr) {
                    @Override
                    public void close() {
                        // Override to prevent freeing - parent owns this
                    }
                };
                list.add(toJava(managed));
            }
        }

        return list;
    }

    // ========================================================================
    // Java → GBLN Conversion
    // ========================================================================

    /**
     * Convert Java object to GBLN value.
     *
     * @param javaValue Java object (Map, List, or primitive)
     * @return Managed GBLN value (caller must close)
     * @throws SerialiseException if conversion fails
     */
    static ManagedValue fromJava(Object javaValue) throws SerialiseException {
        if (javaValue == null) {
            return new ManagedValue(GblnLibrary.INSTANCE.gbln_value_new_null());
        }

        if (javaValue instanceof Boolean) {
            return new ManagedValue(
                    GblnLibrary.INSTANCE.gbln_value_new_bool((Boolean) javaValue)
            );
        }

        if (javaValue instanceof Number) {
            return numberToGbln((Number) javaValue);
        }

        if (javaValue instanceof String) {
            return stringToGbln((String) javaValue);
        }

        if (javaValue instanceof Map) {
            return mapToGbln((Map<?, ?>) javaValue);
        }

        if (javaValue instanceof List) {
            return listToGbln((List<?>) javaValue);
        }

        throw new SerialiseException(
                "Unsupported Java type: " + javaValue.getClass().getName()
        );
    }

    /**
     * Convert Java Number to GBLN value with auto-type selection.
     *
     * @param number Java number
     * @return Managed GBLN value
     */
    private static ManagedValue numberToGbln(Number number) {
        if (number instanceof Float) {
            return new ManagedValue(
                    GblnLibrary.INSTANCE.gbln_value_new_f32(number.floatValue())
            );
        }

        if (number instanceof Double) {
            return new ManagedValue(
                    GblnLibrary.INSTANCE.gbln_value_new_f64(number.doubleValue())
            );
        }

        // Integer types - select smallest fitting type
        long value = number.longValue();

        if (value >= 0) {
            // Unsigned types
            if (value <= 255) {
                return new ManagedValue(
                        GblnLibrary.INSTANCE.gbln_value_new_u8((short) value)
                );
            } else if (value <= 65535) {
                return new ManagedValue(
                        GblnLibrary.INSTANCE.gbln_value_new_u16((int) value)
                );
            } else if (value <= 4294967295L) {
                return new ManagedValue(
                        GblnLibrary.INSTANCE.gbln_value_new_u32(value)
                );
            } else {
                return new ManagedValue(
                        GblnLibrary.INSTANCE.gbln_value_new_u64(value)
                );
            }
        } else {
            // Signed types
            if (value >= -128 && value <= 127) {
                return new ManagedValue(
                        GblnLibrary.INSTANCE.gbln_value_new_i8((byte) value)
                );
            } else if (value >= -32768 && value <= 32767) {
                return new ManagedValue(
                        GblnLibrary.INSTANCE.gbln_value_new_i16((short) value)
                );
            } else if (value >= -2147483648 && value <= 2147483647) {
                return new ManagedValue(
                        GblnLibrary.INSTANCE.gbln_value_new_i32((int) value)
                );
            } else {
                return new ManagedValue(
                        GblnLibrary.INSTANCE.gbln_value_new_i64(value)
                );
            }
        }
    }

    /**
     * Convert Java String to GBLN value with auto-size selection.
     *
     * @param str Java string
     * @return Managed GBLN value
     * @throws SerialiseException if string too long
     */
    private static ManagedValue stringToGbln(String str) throws SerialiseException {
        // Count UTF-8 characters (not bytes)
        int charCount = str.codePointCount(0, str.length());

        // Select appropriate string size
        NativeLong maxLen;
        if (charCount <= 64) {
            maxLen = new NativeLong(64);
        } else if (charCount <= 256) {
            maxLen = new NativeLong(256);
        } else if (charCount <= 1024) {
            maxLen = new NativeLong(1024);
        } else {
            throw new SerialiseException(
                    "String too long: " + charCount + " characters (max 1024)"
            );
        }

        return new ManagedValue(
                GblnLibrary.INSTANCE.gbln_value_new_str(str, maxLen)
        );
    }

    /**
     * Convert Java Map to GBLN object.
     *
     * @param map Java map
     * @return Managed GBLN value
     * @throws SerialiseException if conversion fails
     */
    private static ManagedValue mapToGbln(Map<?, ?> map) throws SerialiseException {
        Pointer objectPtr = GblnLibrary.INSTANCE.gbln_value_new_object();
        if (objectPtr == null) {
            throw new SerialiseException("Failed to create GBLN object");
        }

        ManagedValue object = new ManagedValue(objectPtr);

        try {
            for (Map.Entry<?, ?> entry : map.entrySet()) {
                String key = entry.getKey().toString();
                Object value = entry.getValue();

                // Convert value
                ManagedValue gblnValue = fromJava(value);

                try {
                    // Insert into object
                    int result = GblnLibrary.INSTANCE.gbln_object_insert(
                            objectPtr,
                            key,
                            gblnValue.getPointer()
                    );

                    if (result != GblnLibrary.GBLN_OK) {
                        throw new SerialiseException(
                                "Failed to insert key '" + key + "': " +
                                GblnLibrary.INSTANCE.gbln_get_error_message()
                        );
                    }

                    // Success: ownership transferred to object, don't close gblnValue
                    // Clear pointer to prevent finalize() from freeing it
                    gblnValue.close(); // Safe no-op due to ownership transfer

                } catch (Exception e) {
                    // Failure: we still own gblnValue, must clean up
                    gblnValue.close();
                    throw e;
                }
            }

            return object;

        } catch (Exception e) {
            object.close();
            throw new SerialiseException("Failed to convert Map to GBLN object", e);
        }
    }

    /**
     * Convert Java List to GBLN array.
     *
     * @param list Java list
     * @return Managed GBLN value
     * @throws SerialiseException if conversion fails
     */
    private static ManagedValue listToGbln(List<?> list) throws SerialiseException {
        Pointer arrayPtr = GblnLibrary.INSTANCE.gbln_value_new_array();
        if (arrayPtr == null) {
            throw new SerialiseException("Failed to create GBLN array");
        }

        ManagedValue array = new ManagedValue(arrayPtr);

        try {
            for (Object item : list) {
                // Convert item
                ManagedValue gblnValue = fromJava(item);

                try {
                    // Push to array
                    int result = GblnLibrary.INSTANCE.gbln_array_push(
                            arrayPtr,
                            gblnValue.getPointer()
                    );

                    if (result != GblnLibrary.GBLN_OK) {
                        throw new SerialiseException(
                                "Failed to push to array: " +
                                GblnLibrary.INSTANCE.gbln_get_error_message()
                        );
                    }

                    // Success: ownership transferred to array, don't close gblnValue
                    gblnValue.close(); // Safe no-op due to ownership transfer

                } catch (Exception e) {
                    // Failure: we still own gblnValue, must clean up
                    gblnValue.close();
                    throw e;
                }
            }

            return array;

        } catch (Exception e) {
            array.close();
            throw new SerialiseException("Failed to convert List to GBLN array", e);
        }
    }
}
