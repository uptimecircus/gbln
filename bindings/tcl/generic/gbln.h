/*
 * GBLN Tcl Extension - Header File
 * 
 * Copyright 2025 Vivian Voss
 * SPDX-License-Identifier: Apache-2.0
 * 
 * Tcl C extension for GBLN (Goblin Bounded Lean Notation).
 * Wraps the C FFI library (libgbln) for use in Tcl.
 */

#ifndef GBLN_H
#define GBLN_H

#include <tcl.h>

/* Tcl 9 counts sizes in Tcl_Size (64 bit); Tcl 8.6 in int */
#ifndef TCL_SIZE_MAX
typedef int Tcl_Size;
#endif
#include <stdlib.h>
#include <string.h>
#include <stdint.h>

/*
 * Platform-specific library loading
 */
#ifdef _WIN32
    #include <windows.h>
    #define GBLN_LIB_HANDLE HMODULE
    #define GBLN_LOAD_LIB(path) LoadLibraryA(path)
    #define GBLN_GET_PROC(handle, name) GetProcAddress(handle, name)
    #define GBLN_FREE_LIB(handle) FreeLibrary(handle)
#else
    #include <dlfcn.h>
    #define GBLN_LIB_HANDLE void*
    #define GBLN_LOAD_LIB(path) dlopen(path, RTLD_LAZY)
    #define GBLN_GET_PROC(handle, name) dlsym(handle, name)
    #define GBLN_FREE_LIB(handle) dlclose(handle)
#endif

/*
 * GBLN value types (matching C FFI)
 */
typedef enum {
    GBLN_TYPE_I8 = 0,
    GBLN_TYPE_I16 = 1,
    GBLN_TYPE_I32 = 2,
    GBLN_TYPE_I64 = 3,
    GBLN_TYPE_U8 = 4,
    GBLN_TYPE_U16 = 5,
    GBLN_TYPE_U32 = 6,
    GBLN_TYPE_U64 = 7,
    GBLN_TYPE_F32 = 8,
    GBLN_TYPE_F64 = 9,
    GBLN_TYPE_STR = 10,
    GBLN_TYPE_BOOL = 11,
    GBLN_TYPE_NULL = 12,
    GBLN_TYPE_OBJECT = 13,
    GBLN_TYPE_ARRAY = 14
} GblnValueType;

/*
 * GBLN error codes (matching C FFI)
 */
typedef enum {
    GBLN_OK = 0,
    GBLN_ERROR_PARSE = 1,
    GBLN_ERROR_TYPE = 2,
    GBLN_ERROR_RANGE = 3,
    GBLN_ERROR_IO = 4,
    GBLN_ERROR_MEMORY = 5,
    GBLN_ERROR_INVALID_INPUT = 6,
    GBLN_ERROR_COMPRESSION = 7
} GblnErrorCode;

/*
 * Function pointer types for C FFI
 */
typedef void* GblnValue;
typedef void* GblnConfig;

typedef int (*gbln_parse_fn)(const char* input, GblnValue* out_value);
typedef int (*gbln_parse_file_fn)(const char* path, GblnValue* out_value);
typedef int (*gbln_to_string_fn)(GblnValue value, char** out_string);
typedef int (*gbln_to_string_pretty_fn)(GblnValue value, char** out_string);
typedef void (*gbln_free_value_fn)(GblnValue value);
typedef void (*gbln_free_string_fn)(char* string);
typedef int (*gbln_value_type_fn)(GblnValue value);

typedef int (*gbln_as_i8_fn)(GblnValue value, int8_t* out);
typedef int (*gbln_as_i16_fn)(GblnValue value, int16_t* out);
typedef int (*gbln_as_i32_fn)(GblnValue value, int32_t* out);
typedef int (*gbln_as_i64_fn)(GblnValue value, int64_t* out);
typedef int (*gbln_as_u8_fn)(GblnValue value, uint8_t* out);
typedef int (*gbln_as_u16_fn)(GblnValue value, uint16_t* out);
typedef int (*gbln_as_u32_fn)(GblnValue value, uint32_t* out);
typedef int (*gbln_as_u64_fn)(GblnValue value, uint64_t* out);
typedef int (*gbln_as_f32_fn)(GblnValue value, float* out);
typedef int (*gbln_as_f64_fn)(GblnValue value, double* out);
typedef int (*gbln_as_string_fn)(GblnValue value, const char** out);
typedef int (*gbln_as_bool_fn)(GblnValue value, int* out);

typedef char** (*gbln_object_keys_fn)(GblnValue obj, size_t* count);
typedef GblnValue (*gbln_object_get_fn)(GblnValue obj, const char* key);
typedef void (*gbln_free_keys_fn)(char** keys, size_t count);

typedef size_t (*gbln_array_len_fn)(GblnValue array);
typedef GblnValue (*gbln_array_get_fn)(GblnValue array, size_t index);

typedef GblnValue (*gbln_new_i8_fn)(int8_t value);
typedef GblnValue (*gbln_new_i16_fn)(int16_t value);
typedef GblnValue (*gbln_new_i32_fn)(int32_t value);
typedef GblnValue (*gbln_new_i64_fn)(int64_t value);
typedef GblnValue (*gbln_new_u8_fn)(uint8_t value);
typedef GblnValue (*gbln_new_u16_fn)(uint16_t value);
typedef GblnValue (*gbln_new_u32_fn)(uint32_t value);
typedef GblnValue (*gbln_new_u64_fn)(uint64_t value);
typedef GblnValue (*gbln_new_f32_fn)(float value);
typedef GblnValue (*gbln_new_f64_fn)(double value);
typedef GblnValue (*gbln_new_string_fn)(const char* value);
typedef GblnValue (*gbln_new_bool_fn)(int value);
typedef GblnValue (*gbln_new_null_fn)(void);
typedef GblnValue (*gbln_new_object_fn)(void);
typedef GblnValue (*gbln_new_array_fn)(void);

typedef int (*gbln_object_set_fn)(GblnValue obj, const char* key, GblnValue value);
typedef int (*gbln_array_push_fn)(GblnValue array, GblnValue value);

typedef GblnConfig (*gbln_config_new_fn)(void);
typedef void (*gbln_config_free_fn)(GblnConfig config);
typedef void (*gbln_config_set_compression_fn)(GblnConfig config, int enabled);
typedef int (*gbln_config_get_compression_fn)(GblnConfig config);

typedef int (*gbln_write_io_fn)(GblnValue value, const char* path, GblnConfig config);
typedef int (*gbln_read_io_fn)(const char* path, GblnValue* out_value, GblnConfig config);

typedef const char* (*gbln_get_error_message_fn)(int error_code);

/*
 * Global FFI function pointers
 */
typedef struct {
    GBLN_LIB_HANDLE lib_handle;
    
    gbln_parse_fn parse;
    gbln_parse_file_fn parse_file;
    gbln_to_string_fn to_string;
    gbln_to_string_pretty_fn to_string_pretty;
    gbln_free_value_fn free_value;
    gbln_free_string_fn free_string;
    gbln_value_type_fn value_type;
    
    gbln_as_i8_fn as_i8;
    gbln_as_i16_fn as_i16;
    gbln_as_i32_fn as_i32;
    gbln_as_i64_fn as_i64;
    gbln_as_u8_fn as_u8;
    gbln_as_u16_fn as_u16;
    gbln_as_u32_fn as_u32;
    gbln_as_u64_fn as_u64;
    gbln_as_f32_fn as_f32;
    gbln_as_f64_fn as_f64;
    gbln_as_string_fn as_string;
    gbln_as_bool_fn as_bool;
    
    gbln_object_keys_fn object_keys;
    gbln_object_get_fn object_get;
    gbln_free_keys_fn free_keys;
    
    gbln_array_len_fn array_len;
    gbln_array_get_fn array_get;
    
    gbln_new_i8_fn new_i8;
    gbln_new_i16_fn new_i16;
    gbln_new_i32_fn new_i32;
    gbln_new_i64_fn new_i64;
    gbln_new_u8_fn new_u8;
    gbln_new_u16_fn new_u16;
    gbln_new_u32_fn new_u32;
    gbln_new_u64_fn new_u64;
    gbln_new_f32_fn new_f32;
    gbln_new_f64_fn new_f64;
    gbln_new_string_fn new_string;
    gbln_new_bool_fn new_bool;
    gbln_new_null_fn new_null;
    gbln_new_object_fn new_object;
    gbln_new_array_fn new_array;
    
    gbln_object_set_fn object_set;
    gbln_array_push_fn array_push;
    
    gbln_config_new_fn config_new;
    gbln_config_free_fn config_free;
    gbln_config_set_compression_fn config_set_compression;
    gbln_config_get_compression_fn config_get_compression;
    
    gbln_write_io_fn write_io;
    gbln_read_io_fn read_io;
    
    gbln_get_error_message_fn get_error_message;
} GblnFfi;

/*
 * Global FFI instance (initialised in gbln.c)
 */
extern GblnFfi* g_ffi;

/*
 * Initialisation and cleanup
 */
int Gbln_LoadLibrary(Tcl_Interp* interp);
void Gbln_UnloadLibrary(void);

/*
 * Value conversion (gbln_conversion.c)
 */
int Gbln_ValueToTclObj(Tcl_Interp* interp, GblnValue value, Tcl_Obj** out_obj);
int Gbln_TclObjToValue(Tcl_Interp* interp, Tcl_Obj* obj, GblnValue* out_value);

/*
 * Command implementations (gbln_commands.c)
 */
int Gbln_ParseCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);
int Gbln_ParseFileCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);
int Gbln_ToStringCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);
int Gbln_ToStringPrettyCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);
int Gbln_WriteIoCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);
int Gbln_ReadIoCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);
int Gbln_ConfigCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);

#endif /* GBLN_H */
