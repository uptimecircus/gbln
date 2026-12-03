/*
 * GBLN Tcl Extension - Value Conversion
 *
 * Copyright 2025 Vivian Voss
 * SPDX-License-Identifier: Apache-2.0
 *
 * GBLN to Tcl: objects become dicts (keys in document order), arrays
 * lists, booleans true/false, null the empty string, numbers and strings
 * themselves. An untyped value arrives as the type it is inferred as.
 *
 * Tcl to GBLN: Tcl values are strings, so the representation Tcl holds
 * decides. A dict becomes an object, a list built as a list an array.
 * Anything else is a single value: an integer i64, a double f64, true or
 * false a boolean, the empty string null, any other text a string.
 */

#include "gbln.h"
#include <stdio.h>
#include <string.h>

/* Read the last FFI error into the interpreter result, freeing it */
int Gbln_SetLastError(Tcl_Interp* interp, const char* fallback) {
    char* message = gbln_last_error_message();
    Tcl_SetObjResult(interp, Tcl_NewStringObj(message != NULL ? message : fallback, -1));
    if (message != NULL) {
        gbln_string_free(message);
    }
    return TCL_ERROR;
}

static int Gbln_ObjectToTcl(Tcl_Interp* interp, const struct GblnValue* value, Tcl_Obj** out_obj) {
    uintptr_t count = 0;
    char** keys = gbln_object_keys(value, &count);
    Tcl_Obj* dict = Tcl_NewDictObj();

    for (uintptr_t i = 0; i < count; i++) {
        Tcl_Obj* child;
        if (Gbln_ValueToTclObj(interp, gbln_object_get(value, keys[i]), &child) != TCL_OK) {
            gbln_keys_free(keys, count);
            Tcl_DecrRefCount(dict);
            return TCL_ERROR;
        }
        Tcl_DictObjPut(interp, dict, Tcl_NewStringObj(keys[i], -1), child);
    }
    if (keys != NULL) {
        gbln_keys_free(keys, count);
    }
    *out_obj = dict;
    return TCL_OK;
}

static int Gbln_ArrayToTcl(Tcl_Interp* interp, const struct GblnValue* value, Tcl_Obj** out_obj) {
    uintptr_t len = gbln_array_len(value);
    Tcl_Obj* list = Tcl_NewListObj(0, NULL);

    for (uintptr_t i = 0; i < len; i++) {
        Tcl_Obj* child;
        if (Gbln_ValueToTclObj(interp, gbln_array_get(value, i), &child) != TCL_OK) {
            Tcl_DecrRefCount(list);
            return TCL_ERROR;
        }
        Tcl_ListObjAppendElement(interp, list, child);
    }
    *out_obj = list;
    return TCL_OK;
}

static Tcl_Obj* Gbln_StringToTcl(const struct GblnValue* value) {
    bool ok;
    char* text = gbln_value_as_string(value, &ok);
    Tcl_Obj* obj = Tcl_NewStringObj(text != NULL ? text : "", -1);
    if (text != NULL) {
        gbln_string_free(text);
    }
    return obj;
}

/* Unsigned 64-bit values beyond the wide-int range are given as text */
static Tcl_Obj* Gbln_U64ToTcl(uint64_t n) {
    if (n <= (uint64_t)INT64_MAX) {
        return Tcl_NewWideIntObj((Tcl_WideInt)n);
    }
    char digits[24];
    snprintf(digits, sizeof(digits), "%llu", (unsigned long long)n);
    return Tcl_NewStringObj(digits, -1);
}

int Gbln_ValueToTclObj(Tcl_Interp* interp, const struct GblnValue* value, Tcl_Obj** out_obj) {
    bool ok;
    if (value == NULL) {
        Tcl_SetObjResult(interp, Tcl_NewStringObj("GBLN value missing", -1));
        return TCL_ERROR;
    }

    switch (gbln_value_type(value)) {
        case I8:  *out_obj = Tcl_NewWideIntObj(gbln_value_as_i8(value, &ok)); return TCL_OK;
        case I16: *out_obj = Tcl_NewWideIntObj(gbln_value_as_i16(value, &ok)); return TCL_OK;
        case I32: *out_obj = Tcl_NewWideIntObj(gbln_value_as_i32(value, &ok)); return TCL_OK;
        case I64: *out_obj = Tcl_NewWideIntObj(gbln_value_as_i64(value, &ok)); return TCL_OK;
        case U8:  *out_obj = Tcl_NewWideIntObj(gbln_value_as_u8(value, &ok)); return TCL_OK;
        case U16: *out_obj = Tcl_NewWideIntObj(gbln_value_as_u16(value, &ok)); return TCL_OK;
        case U32: *out_obj = Tcl_NewWideIntObj(gbln_value_as_u32(value, &ok)); return TCL_OK;
        case U64: *out_obj = Gbln_U64ToTcl(gbln_value_as_u64(value, &ok)); return TCL_OK;
        case F32: *out_obj = Tcl_NewDoubleObj(gbln_value_as_f32(value, &ok)); return TCL_OK;
        case F64: *out_obj = Tcl_NewDoubleObj(gbln_value_as_f64(value, &ok)); return TCL_OK;
        case Str: *out_obj = Gbln_StringToTcl(value); return TCL_OK;
        case Bool:
            *out_obj = Tcl_NewStringObj(gbln_value_as_bool(value, &ok) ? "true" : "false", -1);
            return TCL_OK;
        case Null: *out_obj = Tcl_NewObj(); return TCL_OK;
        case Object: return Gbln_ObjectToTcl(interp, value, out_obj);
        case Array: return Gbln_ArrayToTcl(interp, value, out_obj);
    }
    Tcl_SetObjResult(interp, Tcl_NewStringObj("Unknown GBLN value type", -1));
    return TCL_ERROR;
}

/* Insert a converted child; the object takes it over on success */
static int Gbln_DictToValue(Tcl_Interp* interp, Tcl_Obj* obj, struct GblnValue** out_value) {
    struct GblnValue* object = gbln_value_new_object();
    Tcl_DictSearch search;
    Tcl_Obj *key, *child_obj;
    int done;

    if (Tcl_DictObjFirst(interp, obj, &search, &key, &child_obj, &done) != TCL_OK) {
        gbln_value_free(object);
        return TCL_ERROR;
    }
    for (; !done; Tcl_DictObjNext(&search, &key, &child_obj, &done)) {
        struct GblnValue* child;
        if (Gbln_TclObjToValue(interp, child_obj, &child) != TCL_OK) {
            Tcl_DictObjDone(&search);
            gbln_value_free(object);
            return TCL_ERROR;
        }
        if (gbln_object_insert(object, Tcl_GetString(key), child) != Ok) {
            Tcl_DictObjDone(&search);
            gbln_value_free(child);
            gbln_value_free(object);
            return Gbln_SetLastError(interp, "Failed to insert object key");
        }
    }
    Tcl_DictObjDone(&search);
    *out_value = object;
    return TCL_OK;
}

/* Push converted elements; the array takes each over on success */
static int Gbln_ListToValue(Tcl_Interp* interp, Tcl_Obj* obj, struct GblnValue** out_value) {
    Tcl_Size count;
    Tcl_Obj** elements;
    if (Tcl_ListObjGetElements(interp, obj, &count, &elements) != TCL_OK) {
        return TCL_ERROR;
    }

    struct GblnValue* array = gbln_value_new_array();
    for (Tcl_Size i = 0; i < count; i++) {
        struct GblnValue* child;
        if (Gbln_TclObjToValue(interp, elements[i], &child) != TCL_OK) {
            gbln_value_free(array);
            return TCL_ERROR;
        }
        if (gbln_array_push(array, child) != Ok) {
            gbln_value_free(child);
            gbln_value_free(array);
            return Gbln_SetLastError(interp, "Failed to push array element");
        }
    }
    *out_value = array;
    return TCL_OK;
}

/* The smallest of s2, s4 ... s1024 that holds the text; beyond, its length */
static struct GblnValue* Gbln_NewString(Tcl_Obj* obj) {
    const char* text = Tcl_GetString(obj);
    Tcl_Size chars = Tcl_GetCharLength(obj);
    uintptr_t bound = 2;
    while (bound < (uintptr_t)chars && bound < 1024) {
        bound *= 2;
    }
    if (bound < (uintptr_t)chars) {
        bound = (uintptr_t)chars;
    }
    return gbln_value_new_str(text, bound);
}

/* A single value: integer, double, true/false, empty (null) or text */
static struct GblnValue* Gbln_ScalarToValue(Tcl_Obj* obj) {
    Tcl_WideInt wide;
    double real;
    const char* text = Tcl_GetString(obj);

    if (text[0] == '\0') {
        return gbln_value_new_null();
    }
    if (Tcl_GetWideIntFromObj(NULL, obj, &wide) == TCL_OK) {
        return gbln_value_new_i64(wide);
    }
    if (Tcl_GetDoubleFromObj(NULL, obj, &real) == TCL_OK) {
        return gbln_value_new_f64(real);
    }
    if (strcmp(text, "true") == 0 || strcmp(text, "false") == 0) {
        return gbln_value_new_bool(text[0] == 't');
    }
    return Gbln_NewString(obj);
}

int Gbln_TclObjToValue(Tcl_Interp* interp, Tcl_Obj* obj, struct GblnValue** out_value) {
    if (obj->typePtr != NULL && obj->typePtr == Tcl_GetObjType("dict")) {
        return Gbln_DictToValue(interp, obj, out_value);
    }
    if (obj->typePtr != NULL && obj->typePtr == Tcl_GetObjType("list")) {
        return Gbln_ListToValue(interp, obj, out_value);
    }
    *out_value = Gbln_ScalarToValue(obj);
    if (*out_value == NULL) {
        return Gbln_SetLastError(interp, "Failed to create GBLN value");
    }
    return TCL_OK;
}
