/*
 * GBLN Tcl Extension - Value Conversion
 * 
 * Copyright 2025 Vivian Voss
 * SPDX-License-Identifier: Apache-2.0
 * 
 * Bidirectional conversion between Tcl objects and GBLN values.
 * Maps Tcl dicts → GBLN objects, Tcl lists → GBLN arrays.
 */

#include "gbln.h"

/*
 * Convert GBLN value to Tcl object (recursive)
 */
int Gbln_ValueToTclObj(Tcl_Interp* interp, GblnValue value, Tcl_Obj** out_obj) {
    if (g_ffi == NULL) {
        Tcl_SetResult(interp, "GBLN FFI not initialised", TCL_STATIC);
        return TCL_ERROR;
    }
    
    int value_type = g_ffi->value_type(value);
    
    switch (value_type) {
        case GBLN_TYPE_I8: {
            int8_t val;
            if (g_ffi->as_i8(value, &val) != GBLN_OK) {
                Tcl_SetResult(interp, "Failed to extract i8 value", TCL_STATIC);
                return TCL_ERROR;
            }
            *out_obj = Tcl_NewIntObj(val);
            break;
        }
        
        case GBLN_TYPE_I16: {
            int16_t val;
            if (g_ffi->as_i16(value, &val) != GBLN_OK) {
                Tcl_SetResult(interp, "Failed to extract i16 value", TCL_STATIC);
                return TCL_ERROR;
            }
            *out_obj = Tcl_NewIntObj(val);
            break;
        }
        
        case GBLN_TYPE_I32: {
            int32_t val;
            if (g_ffi->as_i32(value, &val) != GBLN_OK) {
                Tcl_SetResult(interp, "Failed to extract i32 value", TCL_STATIC);
                return TCL_ERROR;
            }
            *out_obj = Tcl_NewIntObj(val);
            break;
        }
        
        case GBLN_TYPE_I64: {
            int64_t val;
            if (g_ffi->as_i64(value, &val) != GBLN_OK) {
                Tcl_SetResult(interp, "Failed to extract i64 value", TCL_STATIC);
                return TCL_ERROR;
            }
            *out_obj = Tcl_NewWideIntObj(val);
            break;
        }
        
        case GBLN_TYPE_U8: {
            uint8_t val;
            if (g_ffi->as_u8(value, &val) != GBLN_OK) {
                Tcl_SetResult(interp, "Failed to extract u8 value", TCL_STATIC);
                return TCL_ERROR;
            }
            *out_obj = Tcl_NewIntObj(val);
            break;
        }
        
        case GBLN_TYPE_U16: {
            uint16_t val;
            if (g_ffi->as_u16(value, &val) != GBLN_OK) {
                Tcl_SetResult(interp, "Failed to extract u16 value", TCL_STATIC);
                return TCL_ERROR;
            }
            *out_obj = Tcl_NewIntObj(val);
            break;
        }
        
        case GBLN_TYPE_U32: {
            uint32_t val;
            if (g_ffi->as_u32(value, &val) != GBLN_OK) {
                Tcl_SetResult(interp, "Failed to extract u32 value", TCL_STATIC);
                return TCL_ERROR;
            }
            *out_obj = Tcl_NewWideIntObj(val);
            break;
        }
        
        case GBLN_TYPE_U64: {
            uint64_t val;
            if (g_ffi->as_u64(value, &val) != GBLN_OK) {
                Tcl_SetResult(interp, "Failed to extract u64 value", TCL_STATIC);
                return TCL_ERROR;
            }
            *out_obj = Tcl_NewWideIntObj((int64_t)val);
            break;
        }
        
        case GBLN_TYPE_F32: {
            float val;
            if (g_ffi->as_f32(value, &val) != GBLN_OK) {
                Tcl_SetResult(interp, "Failed to extract f32 value", TCL_STATIC);
                return TCL_ERROR;
            }
            *out_obj = Tcl_NewDoubleObj((double)val);
            break;
        }
        
        case GBLN_TYPE_F64: {
            double val;
            if (g_ffi->as_f64(value, &val) != GBLN_OK) {
                Tcl_SetResult(interp, "Failed to extract f64 value", TCL_STATIC);
                return TCL_ERROR;
            }
            *out_obj = Tcl_NewDoubleObj(val);
            break;
        }
        
        case GBLN_TYPE_STR: {
            const char* val;
            if (g_ffi->as_string(value, &val) != GBLN_OK) {
                Tcl_SetResult(interp, "Failed to extract string value", TCL_STATIC);
                return TCL_ERROR;
            }
            *out_obj = Tcl_NewStringObj(val, -1);
            break;
        }
        
        case GBLN_TYPE_BOOL: {
            int val;
            if (g_ffi->as_bool(value, &val) != GBLN_OK) {
                Tcl_SetResult(interp, "Failed to extract boolean value", TCL_STATIC);
                return TCL_ERROR;
            }
            *out_obj = Tcl_NewBooleanObj(val);
            break;
        }
        
        case GBLN_TYPE_NULL: {
            *out_obj = Tcl_NewObj();
            break;
        }
        
        case GBLN_TYPE_OBJECT: {
            size_t key_count = 0;
            char** keys = g_ffi->object_keys(value, &key_count);
            
            if (keys == NULL) {
                Tcl_SetResult(interp, "Failed to get object keys", TCL_STATIC);
                return TCL_ERROR;
            }
            
            Tcl_Obj* dict_obj = Tcl_NewDictObj();
            
            for (size_t i = 0; i < key_count; i++) {
                GblnValue child_value = g_ffi->object_get(value, keys[i]);
                if (child_value == NULL) {
                    g_ffi->free_keys(keys, key_count);
                    Tcl_SetResult(interp, "Failed to get object value", TCL_STATIC);
                    return TCL_ERROR;
                }
                
                Tcl_Obj* child_obj;
                if (Gbln_ValueToTclObj(interp, child_value, &child_obj) != TCL_OK) {
                    g_ffi->free_keys(keys, key_count);
                    return TCL_ERROR;
                }
                
                Tcl_Obj* key_obj = Tcl_NewStringObj(keys[i], -1);
                Tcl_DictObjPut(interp, dict_obj, key_obj, child_obj);
            }
            
            g_ffi->free_keys(keys, key_count);
            *out_obj = dict_obj;
            break;
        }
        
        case GBLN_TYPE_ARRAY: {
            size_t array_len = g_ffi->array_len(value);
            Tcl_Obj* list_obj = Tcl_NewListObj(0, NULL);
            
            for (size_t i = 0; i < array_len; i++) {
                GblnValue child_value = g_ffi->array_get(value, i);
                if (child_value == NULL) {
                    Tcl_SetResult(interp, "Failed to get array element", TCL_STATIC);
                    return TCL_ERROR;
                }
                
                Tcl_Obj* child_obj;
                if (Gbln_ValueToTclObj(interp, child_value, &child_obj) != TCL_OK) {
                    return TCL_ERROR;
                }
                
                Tcl_ListObjAppendElement(interp, list_obj, child_obj);
            }
            
            *out_obj = list_obj;
            break;
        }
        
        default: {
            Tcl_SetResult(interp, "Unknown GBLN value type", TCL_STATIC);
            return TCL_ERROR;
        }
    }
    
    return TCL_OK;
}

/*
 * Convert Tcl object to GBLN value (recursive)
 * 
 * Type inference rules:
 * - Dict → GBLN object
 * - List → GBLN array
 * - Integer → i64
 * - Wide integer → i64
 * - Double → f64
 * - Boolean → bool
 * - String → string (s256)
 */
int Gbln_TclObjToValue(Tcl_Interp* interp, Tcl_Obj* obj, GblnValue* out_value) {
    if (g_ffi == NULL) {
        Tcl_SetResult(interp, "GBLN FFI not initialised", TCL_STATIC);
        return TCL_ERROR;
    }
    
    /* Try dict first (most specific) */
    Tcl_Obj* dict_test;
    if (Tcl_DictObjSize(interp, obj, (int*)&dict_test) == TCL_OK) {
        /* It's a dict → convert to GBLN object */
        GblnValue gbln_obj = g_ffi->new_object();
        if (gbln_obj == NULL) {
            Tcl_SetResult(interp, "Failed to create GBLN object", TCL_STATIC);
            return TCL_ERROR;
        }
        
        Tcl_DictSearch search;
        Tcl_Obj* key_obj;
        Tcl_Obj* value_obj;
        int done;
        
        if (Tcl_DictObjFirst(interp, obj, &search, &key_obj, &value_obj, &done) != TCL_OK) {
            g_ffi->free_value(gbln_obj);
            return TCL_ERROR;
        }
        
        while (!done) {
            const char* key = Tcl_GetString(key_obj);
            
            GblnValue child_value;
            if (Gbln_TclObjToValue(interp, value_obj, &child_value) != TCL_OK) {
                g_ffi->free_value(gbln_obj);
                Tcl_DictObjDone(&search);
                return TCL_ERROR;
            }
            
            if (g_ffi->object_set(gbln_obj, key, child_value) != GBLN_OK) {
                g_ffi->free_value(child_value);
                g_ffi->free_value(gbln_obj);
                Tcl_DictObjDone(&search);
                Tcl_SetResult(interp, "Failed to set object key", TCL_STATIC);
                return TCL_ERROR;
            }
            
            Tcl_DictObjNext(&search, &key_obj, &value_obj, &done);
        }
        
        Tcl_DictObjDone(&search);
        *out_value = gbln_obj;
        return TCL_OK;
    }
    
    /* Try list */
    int list_len;
    if (Tcl_ListObjLength(interp, obj, &list_len) == TCL_OK && list_len > 0) {
        /* It's a list → convert to GBLN array */
        GblnValue gbln_array = g_ffi->new_array();
        if (gbln_array == NULL) {
            Tcl_SetResult(interp, "Failed to create GBLN array", TCL_STATIC);
            return TCL_ERROR;
        }
        
        for (int i = 0; i < list_len; i++) {
            Tcl_Obj* elem_obj;
            if (Tcl_ListObjIndex(interp, obj, i, &elem_obj) != TCL_OK) {
                g_ffi->free_value(gbln_array);
                return TCL_ERROR;
            }
            
            GblnValue child_value;
            if (Gbln_TclObjToValue(interp, elem_obj, &child_value) != TCL_OK) {
                g_ffi->free_value(gbln_array);
                return TCL_ERROR;
            }
            
            if (g_ffi->array_push(gbln_array, child_value) != GBLN_OK) {
                g_ffi->free_value(child_value);
                g_ffi->free_value(gbln_array);
                Tcl_SetResult(interp, "Failed to push array element", TCL_STATIC);
                return TCL_ERROR;
            }
        }
        
        *out_value = gbln_array;
        return TCL_OK;
    }
    
    /* Try boolean */
    int bool_val;
    if (Tcl_GetBooleanFromObj(NULL, obj, &bool_val) == TCL_OK) {
        *out_value = g_ffi->new_bool(bool_val);
        if (*out_value == NULL) {
            Tcl_SetResult(interp, "Failed to create GBLN boolean", TCL_STATIC);
            return TCL_ERROR;
        }
        return TCL_OK;
    }
    
    /* Try wide integer (int64) */
    Tcl_WideInt wide_val;
    if (Tcl_GetWideIntFromObj(NULL, obj, &wide_val) == TCL_OK) {
        *out_value = g_ffi->new_i64(wide_val);
        if (*out_value == NULL) {
            Tcl_SetResult(interp, "Failed to create GBLN i64", TCL_STATIC);
            return TCL_ERROR;
        }
        return TCL_OK;
    }
    
    /* Try regular integer */
    int int_val;
    if (Tcl_GetIntFromObj(NULL, obj, &int_val) == TCL_OK) {
        *out_value = g_ffi->new_i64(int_val);
        if (*out_value == NULL) {
            Tcl_SetResult(interp, "Failed to create GBLN i64", TCL_STATIC);
            return TCL_ERROR;
        }
        return TCL_OK;
    }
    
    /* Try double */
    double double_val;
    if (Tcl_GetDoubleFromObj(NULL, obj, &double_val) == TCL_OK) {
        *out_value = g_ffi->new_f64(double_val);
        if (*out_value == NULL) {
            Tcl_SetResult(interp, "Failed to create GBLN f64", TCL_STATIC);
            return TCL_ERROR;
        }
        return TCL_OK;
    }
    
    /* Fallback: treat as string */
    const char* str_val = Tcl_GetString(obj);
    *out_value = g_ffi->new_string(str_val);
    if (*out_value == NULL) {
        Tcl_SetResult(interp, "Failed to create GBLN string", TCL_STATIC);
        return TCL_ERROR;
    }
    
    return TCL_OK;
}
